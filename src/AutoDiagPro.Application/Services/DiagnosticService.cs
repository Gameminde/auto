// File: AutoDiagPro.Application/Services/DiagnosticService.cs

namespace AutoDiagPro.Application.Services;

using AutoDiagPro.Core.Interfaces;
using AutoDiagPro.Core.Entities;
using AutoDiagPro.Core.Enums;
using AutoDiagPro.Core.Events;
using AutoDiagPro.Core.Exceptions;
using AutoDiagPro.Communication.J2534;
using AutoDiagPro.Communication.J2534.Native;
using AutoDiagPro.Communication.Transport;
using AutoDiagPro.Communication.Protocols;
using Microsoft.Extensions.Logging;

/// <summary>
/// Main diagnostic service that orchestrates all diagnostic operations.
/// Implements IDiagnosticService to provide high-level diagnostic functionality.
/// </summary>
public class DiagnosticService : IDiagnosticService, IDisposable
{
    private readonly ILogger<DiagnosticService>? _logger;
    private readonly ILoggerFactory? _loggerFactory;
    private readonly IVehicleRepository? _vehicleRepository;
    private readonly IDiagnosticSessionRepository? _sessionRepository;

    private IVciDevice? _activeDevice;
    private IChannel? _activeChannel;
    private ITransportLayer? _activeTransport;
    private IDiagnosticProtocol? _activeProtocol;
    private Vehicle? _currentVehicle;
    private DiagnosticState _currentState = DiagnosticState.Disconnected;
    private bool _disposed;

    /// <inheritdoc/>
    public DiagnosticState CurrentState => _currentState;

    /// <inheritdoc/>
    public Vehicle? CurrentVehicle => _currentVehicle;

    /// <inheritdoc/>
    public IVciDevice? ActiveDevice => _activeDevice;

    /// <inheritdoc/>
    public bool IsConnected => _currentState == DiagnosticState.Connected && 
                               _activeDevice?.IsConnected == true;

    /// <inheritdoc/>
    public event EventHandler<ConnectionStateChangedEventArgs>? ConnectionStateChanged;

    /// <inheritdoc/>
    public event EventHandler<DTCReceivedEventArgs>? DtcReceived;

    /// <inheritdoc/>
    public event EventHandler<DiagnosticEventArgs>? LiveDataUpdated;

    /// <summary>
    /// Initializes a new instance of the <see cref="DiagnosticService"/> class.
    /// </summary>
    /// <param name="loggerFactory">Logger factory.</param>
    /// <param name="vehicleRepository">Vehicle repository.</param>
    /// <param name="sessionRepository">Session repository.</param>
    /// <param name="logger">Optional logger.</param>
    public DiagnosticService(
        ILoggerFactory? loggerFactory = null,
        IVehicleRepository? vehicleRepository = null,
        IDiagnosticSessionRepository? sessionRepository = null,
        ILogger<DiagnosticService>? logger = null)
    {
        _loggerFactory = loggerFactory;
        _vehicleRepository = vehicleRepository;
        _sessionRepository = sessionRepository;
        _logger = logger;
    }

    /// <inheritdoc/>
    public async Task<bool> ConnectAsync(
        IVciDevice device,
        ProtocolType protocol,
        CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();

        if (device == null)
            throw new ArgumentNullException(nameof(device));

        try
        {
            SetState(DiagnosticState.Connecting, protocol);

            _activeDevice = device;

            // Open device if not already open
            if (!device.IsOpen)
            {
                await device.OpenAsync(cancellationToken);
            }

            // Determine baud rate and flags based on protocol
            var (baudRate, flags) = GetProtocolParameters(protocol);

            // Create channel
            _activeChannel = await device.CreateChannelAsync(protocol, baudRate, flags, cancellationToken);

            // Create transport layer
            if (_activeChannel is J2534Channel j2534Channel)
            {
                _activeTransport = new IsoTpTransport(j2534Channel);
                await _activeTransport.InitializeAsync(_activeChannel, cancellationToken);
            }
            else
            {
                throw new VciException("Unsupported channel type");
            }

            // Create protocol client
            _activeProtocol = CreateProtocolClient(protocol);
            await _activeProtocol.InitializeAsync(_activeTransport, cancellationToken);

            // Start session if UDS
            if (_activeProtocol is UdsClient udsClient)
            {
                await udsClient.StartSessionAsync((byte)SessionType.Default, cancellationToken);
                udsClient.StartHeartbeat(2000);
            }

            SetState(DiagnosticState.Connected, protocol);

            _logger?.LogInformation("Connected to vehicle via {Protocol} on {Device}",
                protocol, device.DeviceName);

            return true;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Failed to connect");
            SetState(DiagnosticState.Error, protocol, ex.Message);
            await DisconnectAsync();
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task DisconnectAsync()
    {
        var previousState = _currentState;

        try
        {
            if (_currentState != DiagnosticState.Disconnected)
            {
                SetState(DiagnosticState.Disconnecting);
            }

            // Stop protocol heartbeat
            if (_activeProtocol is UdsClient udsClient)
            {
                udsClient.StopHeartbeat();
            }

            // End protocol session
            if (_activeProtocol != null)
            {
                try
                {
                    await _activeProtocol.EndSessionAsync();
                }
                catch (Exception ex)
                {
                    _logger?.LogWarning(ex, "Error ending protocol session");
                }
                _activeProtocol.Dispose();
                _activeProtocol = null;
            }

            // Dispose transport
            _activeTransport?.Dispose();
            _activeTransport = null;

            // Disconnect channel
            if (_activeChannel != null)
            {
                try
                {
                    await _activeChannel.DisconnectAsync();
                }
                catch (Exception ex)
                {
                    _logger?.LogWarning(ex, "Error disconnecting channel");
                }
                _activeChannel.Dispose();
                _activeChannel = null;
            }

            // Don't close the device here - VciDeviceManager owns it
            _activeDevice = null;
            _currentVehicle = null;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error during disconnect");
        }
        finally
        {
            SetState(DiagnosticState.Disconnected);
        }
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<DtcRecord>> ReadAllDtcsAsync(CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        EnsureConnected();

        var dtcRecords = new List<DtcRecord>();

        try
        {
            if (_activeProtocol is UdsClient udsClient)
            {
                // Read stored DTCs via UDS
                var dtcData = await udsClient.ReadDtcByStatusMaskAsync(0xFF, cancellationToken);

                foreach (var (dtcBytes, status) in dtcData)
                {
                    var dtcCode = ConvertBytesToDtcCode(dtcBytes);
                    var record = new DtcRecord
                    {
                        Id = Guid.NewGuid(),
                        DtcCode = dtcCode,
                        StatusByte = status,
                        RecordedAt = DateTime.UtcNow,
                        EcuAddress = _activeTransport?.TargetAddress.ToString("X"),
                    };

                    dtcRecords.Add(record);
                    DtcReceived?.Invoke(this, new DTCReceivedEventArgs(record));
                }
            }
            else if (_activeProtocol is Obd2Client obd2Client)
            {
                // Read DTCs via OBD-II Mode 03
                var dtcCodes = await obd2Client.ReadStoredDtcsAsync(cancellationToken);

                foreach (var dtcCode in dtcCodes)
                {
                    var record = new DtcRecord
                    {
                        Id = Guid.NewGuid(),
                        DtcCode = dtcCode,
                        RecordedAt = DateTime.UtcNow,
                    };

                    dtcRecords.Add(record);
                    DtcReceived?.Invoke(this, new DTCReceivedEventArgs(record));
                }
            }

            _logger?.LogInformation("Read {Count} DTCs", dtcRecords.Count);
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error reading DTCs");
            throw;
        }

        return dtcRecords;
    }

    /// <inheritdoc/>
    public async Task<bool> ClearDtcsAsync(CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        EnsureConnected();

        try
        {
            if (_activeProtocol is UdsClient udsClient)
            {
                await udsClient.ClearDtcAsync(0xFFFFFF, cancellationToken);
            }
            else if (_activeProtocol is Obd2Client obd2Client)
            {
                await obd2Client.ClearDtcsAsync(cancellationToken);
            }

            _logger?.LogInformation("DTCs cleared successfully");
            return true;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error clearing DTCs");
            return false;
        }
    }

    /// <inheritdoc/>
    public async Task<Vehicle> ReadVehicleIdentificationAsync(CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        EnsureConnected();

        var vehicle = new Vehicle
        {
            Id = Guid.NewGuid(),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        try
        {
            string? vin = null;

            if (_activeProtocol is UdsClient udsClient)
            {
                vin = await udsClient.ReadVinAsync(cancellationToken);
            }
            else if (_activeProtocol is Obd2Client obd2Client)
            {
                vin = await obd2Client.ReadVinAsync(cancellationToken);
            }

                vehicle.Vin = vin;
                // VIN will be decoded by accessing computed properties (Year, ManufacturerCode, etc.)

            _currentVehicle = vehicle;

            _logger?.LogInformation("Read VIN: {Vin}", vin);
        }
        catch (Exception ex)
        {
            _logger?.LogWarning(ex, "Error reading vehicle identification");
        }

        return vehicle;
    }

    /// <inheritdoc/>
    public async Task<IDictionary<ushort, object>> ReadLiveDataAsync(
        IEnumerable<ushort> pids,
        CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        EnsureConnected();

        var results = new Dictionary<ushort, object>();

        if (_activeProtocol is UdsClient udsClient)
        {
            foreach (var pid in pids)
            {
                try
                {
                    var data = await udsClient.ReadDataByIdentifierAsync(pid, cancellationToken);
                    results[pid] = data;

                    LiveDataUpdated?.Invoke(this, new DiagnosticEventArgs(true, null, (byte)(pid >> 8), data));
                }
                catch (Exception ex)
                {
                    _logger?.LogDebug(ex, "Error reading PID 0x{Pid:X4}", pid);
                }
            }
        }
        else if (_activeProtocol is Obd2Client obd2Client)
        {
            foreach (var pid in pids)
            {
                try
                {
                    var data = await obd2Client.ReadCurrentDataAsync((byte)pid, cancellationToken);
                    results[pid] = data;

                    LiveDataUpdated?.Invoke(this, new DiagnosticEventArgs(true, null, (byte)pid, data));
                }
                catch (Exception ex)
                {
                    _logger?.LogDebug(ex, "Error reading PID 0x{Pid:X2}", pid);
                }
            }
        }

        return results;
    }

    /// <inheritdoc/>
    public async Task<DiagnosticSession> StartSessionAsync(Vehicle vehicle, string? technicianName = null)
    {
        var session = new DiagnosticSession
        {
            Id = Guid.NewGuid(),
            VehicleId = vehicle.Id,
            Vehicle = vehicle,
            StartTime = DateTime.UtcNow,
            Status = SessionStatus.InProgress,
            TechnicianName = technicianName,
            VciDevice = _activeDevice?.DeviceName,
            ProtocolUsed = _activeProtocol?.ProtocolType.ToString()
        };

        if (_sessionRepository != null)
        {
            await _sessionRepository.AddAsync(session);
        }

        _logger?.LogInformation("Started diagnostic session {SessionId}", session.Id);

        return session;
    }

    /// <inheritdoc/>
    public async Task EndSessionAsync(DiagnosticSession session, string? notes = null)
    {
        session.End(notes);

        if (_sessionRepository != null)
        {
            await _sessionRepository.UpdateAsync(session);
        }

        _logger?.LogInformation("Ended diagnostic session {SessionId}", session.Id);
    }

    private void SetState(DiagnosticState newState, ProtocolType? protocol = null, string? errorMessage = null)
    {
        var previousState = _currentState;
        _currentState = newState;

        ConnectionStateChanged?.Invoke(this, new ConnectionStateChangedEventArgs(
            previousState, newState, protocol, _activeDevice?.DeviceName));
    }

    private static (uint baudRate, uint flags) GetProtocolParameters(ProtocolType protocol)
    {
        return protocol switch
        {
            ProtocolType.ISO15765 or ProtocolType.UDS or ProtocolType.OBD2 => (500000u, 0u),
            ProtocolType.CAN => (500000u, 0u),
            ProtocolType.KWP2000 => (10400u, 0u),
            ProtocolType.ISO9141 => (10400u, 0u),
            ProtocolType.J1850VPW => (10400u, 0u),
            ProtocolType.J1850PWM => (41600u, 0u),
            _ => (500000u, 0u)
        };
    }

    private IDiagnosticProtocol CreateProtocolClient(ProtocolType protocol)
    {
        return protocol switch
        {
            ProtocolType.UDS => new UdsClient(_loggerFactory?.CreateLogger<UdsClient>()),
            ProtocolType.OBD2 => new Obd2Client(_loggerFactory?.CreateLogger<Obd2Client>()),
            ProtocolType.ISO15765 => new UdsClient(_loggerFactory?.CreateLogger<UdsClient>()),
            _ => throw new ArgumentException($"Unsupported protocol: {protocol}", nameof(protocol))
        };
    }

    private static string ConvertBytesToDtcCode(byte[] dtcBytes)
    {
        if (dtcBytes.Length < 2)
            return "Unknown";

        return DtcRecord.FromBytes(dtcBytes[0], dtcBytes[1]);
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
        {
            throw new ObjectDisposedException(nameof(DiagnosticService));
        }
    }

    private void EnsureConnected()
    {
        if (!IsConnected)
        {
            throw new InvalidOperationException("Not connected to a vehicle. Call ConnectAsync first.");
        }
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_disposed) return;

        DisconnectAsync().GetAwaiter().GetResult();
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}
