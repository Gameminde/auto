// File: AutoDiagPro.Communication/Protocols/Obd2Client.cs

namespace AutoDiagPro.Communication.Protocols;

using AutoDiagPro.Core.Interfaces;
using AutoDiagPro.Core.Enums;
using AutoDiagPro.Core.Exceptions;
using AutoDiagPro.Core.Events;
using Microsoft.Extensions.Logging;

/// <summary>
/// OBD-II client implementation per SAE J1979 / ISO 15031-5.
/// Provides standard OBD-II Mode 01-09 services.
/// </summary>
public class Obd2Client : IDiagnosticProtocol
{
    private readonly ILogger<Obd2Client>? _logger;
    private ITransportLayer? _transport;
    private bool _disposed;

    /// <inheritdoc/>
    public ProtocolType ProtocolType => ProtocolType.OBD2;

    /// <inheritdoc/>
    public byte SourceAddress { get; set; } = 0xF1;

    /// <inheritdoc/>
    public byte TargetAddress { get; set; } = 0x33; // OBD functional address

    /// <inheritdoc/>
    public int ResponseTimeoutMs { get; set; } = 5000;

    /// <inheritdoc/>
    public bool IsSessionActive => _transport?.IsConnected ?? false;

    /// <inheritdoc/>
    public byte CurrentSession => 0x01; // OBD is always "default" session

    /// <inheritdoc/>
    public event EventHandler<DiagnosticEventArgs>? ResponseReceived;

    /// <inheritdoc/>
    public event EventHandler<DiagnosticEventArgs>? NegativeResponseReceived;

    /// <summary>
    /// Initializes a new instance of the <see cref="Obd2Client"/> class.
    /// </summary>
    /// <param name="logger">Optional logger.</param>
    public Obd2Client(ILogger<Obd2Client>? logger = null)
    {
        _logger = logger;
    }

    /// <inheritdoc/>
    public async Task InitializeAsync(ITransportLayer transport, CancellationToken cancellationToken = default)
    {
        _transport = transport ?? throw new ArgumentNullException(nameof(transport));
        _logger?.LogInformation("OBD-II client initialized");
        await Task.CompletedTask;
    }

    /// <inheritdoc/>
    public async Task<byte[]> SendRequestAsync(byte[] request, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        EnsureInitialized();

        _logger?.LogDebug("OBD TX: {Data}", BitConverter.ToString(request));

        var response = await _transport!.SendAndReceiveAsync(request, cancellationToken);

        _logger?.LogDebug("OBD RX: {Data}", BitConverter.ToString(response));

        // Check for negative response
        if (response.Length >= 3 && response[0] == 0x7F)
        {
            NegativeResponseReceived?.Invoke(this, new DiagnosticEventArgs(request, response, false));
            throw ProtocolException.FromNegativeResponse(response);
        }

        ResponseReceived?.Invoke(this, new DiagnosticEventArgs(request, response, true));
        return response;
    }

    /// <inheritdoc/>
    public async Task<byte[]> SendRequestWithRetryAsync(
        byte[] request,
        int maxRetries = 3,
        int retryDelayMs = 100,
        CancellationToken cancellationToken = default)
    {
        Exception? lastException = null;

        for (int attempt = 0; attempt <= maxRetries; attempt++)
        {
            try
            {
                return await SendRequestAsync(request, cancellationToken);
            }
            catch (CommunicationException ex)
            {
                lastException = ex;
                if (attempt < maxRetries)
                {
                    await Task.Delay(retryDelayMs, cancellationToken);
                }
            }
        }

        throw lastException ?? new CommunicationException("Max retries exceeded", "SendRequestWithRetry");
    }

    /// <inheritdoc/>
    public Task<bool> StartSessionAsync(byte sessionType, CancellationToken cancellationToken = default)
    {
        // OBD-II doesn't have session control
        return Task.FromResult(true);
    }

    /// <inheritdoc/>
    public Task EndSessionAsync(CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public Task SendTesterPresentAsync(bool suppressResponse = true, CancellationToken cancellationToken = default)
    {
        // OBD-II doesn't require TesterPresent
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public void StartHeartbeat(int intervalMs = 2000)
    {
        // OBD-II doesn't require heartbeat
    }

    /// <inheritdoc/>
    public void StopHeartbeat()
    {
        // Nothing to stop
    }

    #region OBD-II Mode Services

    /// <summary>
    /// Mode 01: Request current powertrain data.
    /// </summary>
    /// <param name="pid">Parameter ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>PID data bytes.</returns>
    public async Task<byte[]> ReadCurrentDataAsync(byte pid, CancellationToken cancellationToken = default)
    {
        var request = new byte[] { 0x01, pid };
        var response = await SendRequestAsync(request, cancellationToken);

        // Response: [Mode+0x40] [PID] [Data...]
        if (response.Length <= 2)
        {
            return Array.Empty<byte>();
        }

        var data = new byte[response.Length - 2];
        Array.Copy(response, 2, data, 0, data.Length);
        return data;
    }

    /// <summary>
    /// Mode 03: Request stored DTCs.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of DTC strings.</returns>
    public async Task<List<string>> ReadStoredDtcsAsync(CancellationToken cancellationToken = default)
    {
        var request = new byte[] { 0x03 };
        var response = await SendRequestAsync(request, cancellationToken);

        return ParseDtcResponse(response);
    }

    /// <summary>
    /// Mode 04: Clear DTCs and stored values.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    public async Task ClearDtcsAsync(CancellationToken cancellationToken = default)
    {
        var request = new byte[] { 0x04 };
        await SendRequestAsync(request, cancellationToken);
        _logger?.LogInformation("OBD-II DTCs cleared");
    }

    /// <summary>
    /// Mode 07: Request pending DTCs (MIL on during current drive cycle).
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of pending DTC strings.</returns>
    public async Task<List<string>> ReadPendingDtcsAsync(CancellationToken cancellationToken = default)
    {
        var request = new byte[] { 0x07 };
        var response = await SendRequestAsync(request, cancellationToken);

        return ParseDtcResponse(response);
    }

    /// <summary>
    /// Mode 09: Request vehicle information (VIN, calibration IDs, etc.).
    /// </summary>
    /// <param name="infoType">Information type (0x02 = VIN).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Information data bytes.</returns>
    public async Task<byte[]> ReadVehicleInfoAsync(byte infoType, CancellationToken cancellationToken = default)
    {
        var request = new byte[] { 0x09, infoType };
        var response = await SendRequestAsync(request, cancellationToken);

        // Response: [Mode+0x40] [InfoType] [NumItems] [Data...]
        if (response.Length <= 3)
        {
            return Array.Empty<byte>();
        }

        var data = new byte[response.Length - 3];
        Array.Copy(response, 3, data, 0, data.Length);
        return data;
    }

    /// <summary>
    /// Reads the VIN via OBD-II Mode 09 PID 02.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The VIN string.</returns>
    public async Task<string> ReadVinAsync(CancellationToken cancellationToken = default)
    {
        var data = await ReadVehicleInfoAsync(0x02, cancellationToken);
        return System.Text.Encoding.ASCII.GetString(data).TrimEnd('\0');
    }

    /// <summary>
    /// Reads supported PIDs for Mode 01.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of supported PIDs.</returns>
    public async Task<List<byte>> GetSupportedPidsAsync(CancellationToken cancellationToken = default)
    {
        var supportedPids = new List<byte>();
        byte[] pidRanges = { 0x00, 0x20, 0x40, 0x60, 0x80, 0xA0, 0xC0, 0xE0 };

        foreach (var rangePid in pidRanges)
        {
            try
            {
                var data = await ReadCurrentDataAsync(rangePid, cancellationToken);
                if (data.Length >= 4)
                {
                    // Each bit represents a supported PID
                    uint supported = ((uint)data[0] << 24) | ((uint)data[1] << 16) |
                                    ((uint)data[2] << 8) | data[3];

                    for (int i = 0; i < 32; i++)
                    {
                        if ((supported & (1u << (31 - i))) != 0)
                        {
                            supportedPids.Add((byte)(rangePid + i + 1));
                        }
                    }

                    // If PID range+0x20 is not supported, stop
                    if ((supported & 0x01) == 0)
                    {
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger?.LogDebug(ex, "No more PIDs supported after 0x{Pid:X2}", rangePid);
                break;
            }
        }

        return supportedPids;
    }

    /// <summary>
    /// Reads common OBD-II values.
    /// </summary>
    public async Task<Obd2Data> ReadCommonDataAsync(CancellationToken cancellationToken = default)
    {
        var data = new Obd2Data();

        try
        {
            // Engine RPM (PID 0x0C)
            var rpmData = await ReadCurrentDataAsync(0x0C, cancellationToken);
            if (rpmData.Length >= 2)
            {
                data.EngineRpm = ((rpmData[0] * 256) + rpmData[1]) / 4.0;
            }
        }
        catch { }

        try
        {
            // Vehicle Speed (PID 0x0D)
            var speedData = await ReadCurrentDataAsync(0x0D, cancellationToken);
            if (speedData.Length >= 1)
            {
                data.VehicleSpeed = speedData[0];
            }
        }
        catch { }

        try
        {
            // Coolant Temperature (PID 0x05)
            var tempData = await ReadCurrentDataAsync(0x05, cancellationToken);
            if (tempData.Length >= 1)
            {
                data.CoolantTemp = tempData[0] - 40;
            }
        }
        catch { }

        try
        {
            // Engine Load (PID 0x04)
            var loadData = await ReadCurrentDataAsync(0x04, cancellationToken);
            if (loadData.Length >= 1)
            {
                data.EngineLoad = loadData[0] * 100.0 / 255.0;
            }
        }
        catch { }

        return data;
    }

    #endregion

    private static List<string> ParseDtcResponse(byte[] response)
    {
        var dtcs = new List<string>();

        // Response: [Mode+0x40] [NumDTCs] [DTC1 High] [DTC1 Low] [DTC2 High] [DTC2 Low] ...
        if (response.Length < 2)
        {
            return dtcs;
        }

        for (int i = 2; i + 1 < response.Length; i += 2)
        {
            var dtcCode = Core.Entities.DtcRecord.FromBytes(response[i], response[i + 1]);
            if (dtcCode != "P0000") // Skip empty codes
            {
                dtcs.Add(dtcCode);
            }
        }

        return dtcs;
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
        {
            throw new ObjectDisposedException(nameof(Obd2Client));
        }
    }

    private void EnsureInitialized()
    {
        if (_transport == null)
        {
            throw new InvalidOperationException("OBD-II client not initialized. Call InitializeAsync first.");
        }
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}

/// <summary>
/// Common OBD-II data values.
/// </summary>
public class Obd2Data
{
    /// <summary>Engine RPM.</summary>
    public double? EngineRpm { get; set; }
    
    /// <summary>Vehicle speed in km/h.</summary>
    public int? VehicleSpeed { get; set; }
    
    /// <summary>Coolant temperature in Celsius.</summary>
    public int? CoolantTemp { get; set; }
    
    /// <summary>Engine load percentage.</summary>
    public double? EngineLoad { get; set; }
    
    /// <summary>Throttle position percentage.</summary>
    public double? ThrottlePosition { get; set; }
    
    /// <summary>Fuel system status.</summary>
    public byte? FuelSystemStatus { get; set; }
}
