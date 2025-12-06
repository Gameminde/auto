// File: AutoDiagPro.Communication/Protocols/UdsClient.cs

namespace AutoDiagPro.Communication.Protocols;

using AutoDiagPro.Core.Interfaces;
using AutoDiagPro.Core.Enums;
using AutoDiagPro.Core.Exceptions;
using AutoDiagPro.Core.Events;
using AutoDiagPro.Core.Constants;
using Microsoft.Extensions.Logging;

/// <summary>
/// UDS (Unified Diagnostic Services) client implementation per ISO 14229-1.
/// Provides high-level diagnostic service methods.
/// </summary>
public class UdsClient : IDiagnosticProtocol
{
    private readonly ILogger<UdsClient>? _logger;
    private ITransportLayer? _transport;
    private CancellationTokenSource? _heartbeatCts;
    private Task? _heartbeatTask;

    private bool _disposed;
    private byte _currentSession = (byte)SessionType.Default;
    private bool _sessionActive;

    /// <inheritdoc/>
    public ProtocolType ProtocolType => ProtocolType.UDS;

    /// <inheritdoc/>
    public byte SourceAddress { get; set; } = 0xF1; // Tester address

    /// <inheritdoc/>
    public byte TargetAddress { get; set; } = 0x01; // ECU address

    /// <inheritdoc/>
    public int ResponseTimeoutMs { get; set; } = 5000;

    /// <inheritdoc/>
    public bool IsSessionActive => _sessionActive;

    /// <inheritdoc/>
    public byte CurrentSession => _currentSession;

    /// <inheritdoc/>
    public event EventHandler<DiagnosticEventArgs>? ResponseReceived;

    /// <inheritdoc/>
    public event EventHandler<DiagnosticEventArgs>? NegativeResponseReceived;

    /// <summary>
    /// Initializes a new instance of the <see cref="UdsClient"/> class.
    /// </summary>
    /// <param name="logger">Optional logger.</param>
    public UdsClient(ILogger<UdsClient>? logger = null)
    {
        _logger = logger;
    }

    /// <inheritdoc/>
    public async Task InitializeAsync(ITransportLayer transport, CancellationToken cancellationToken = default)
    {
        _transport = transport ?? throw new ArgumentNullException(nameof(transport));
        
        _logger?.LogInformation("UDS client initialized");
        await Task.CompletedTask;
    }

    /// <inheritdoc/>
    public async Task<byte[]> SendRequestAsync(byte[] request, CancellationToken cancellationToken = default)
    {
        return await SendRequestInternalAsync(request, 0, cancellationToken);
    }

    private async Task<byte[]> SendRequestInternalAsync(byte[] request, int pendingRetryCount, CancellationToken cancellationToken)
    {
        const int MaxPendingRetries = 50; // Maximum 50 retries × 100ms = 5 seconds

        ThrowIfDisposed();
        EnsureInitialized();

        if (request == null || request.Length == 0)
        {
            throw new ArgumentException("Request cannot be null or empty", nameof(request));
        }

        _logger?.LogDebug("TX: {Data}", BitConverter.ToString(request));

        byte[] response;
        
        try
        {
            response = await _transport!.SendAndReceiveAsync(request, cancellationToken);
        }
        catch (CommunicationException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new CommunicationException($"UDS request failed: {ex.Message}", "SendRequest", ex);
        }

        _logger?.LogDebug("RX: {Data}", BitConverter.ToString(response));

        // Check for negative response
        if (response.Length >= 3 && response[0] == UdsServiceIds.NegativeResponse)
        {
            var serviceId = response[1];
            var nrc = response[2];

            var args = new DiagnosticEventArgs(request, response, false, GetNrcDescription(nrc));
            NegativeResponseReceived?.Invoke(this, args);

            // Handle "Response Pending" (0x78) with max retry limit
            if (nrc == NrcCodes.ResponsePending)
            {
                if (pendingRetryCount >= MaxPendingRetries)
                {
                    throw new CommunicationException(
                        $"Response pending timeout after {MaxPendingRetries} retries", 
                        "SendRequest");
                }

                _logger?.LogDebug("Response pending ({Count}/{Max}), waiting...", 
                    pendingRetryCount + 1, MaxPendingRetries);
                await Task.Delay(100, cancellationToken);
                return await SendRequestInternalAsync(request, pendingRetryCount + 1, cancellationToken);
            }

            throw ProtocolException.FromNegativeResponse(response);
        }

        // Validate positive response
        if (response.Length > 0 && response[0] != (request[0] + 0x40))
        {
            _logger?.LogWarning("Unexpected response SID: expected 0x{Expected:X2}, got 0x{Actual:X2}",
                request[0] + 0x40, response[0]);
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
            catch (ProtocolException ex) when (IsRetryableNrc(ex.NegativeResponseCode))
            {
                lastException = ex;
                _logger?.LogDebug("Retry {Attempt}/{Max} after NRC 0x{Nrc:X2}",
                    attempt + 1, maxRetries, ex.NegativeResponseCode);

                if (attempt < maxRetries)
                {
                    await Task.Delay(retryDelayMs, cancellationToken);
                }
            }
            catch (CommunicationException ex)
            {
                lastException = ex;
                _logger?.LogDebug("Retry {Attempt}/{Max} after timeout", attempt + 1, maxRetries);

                if (attempt < maxRetries)
                {
                    await Task.Delay(retryDelayMs, cancellationToken);
                }
            }
        }

        throw lastException ?? new CommunicationException("Max retries exceeded", "SendRequestWithRetry");
    }

    /// <inheritdoc/>
    public async Task<bool> StartSessionAsync(byte sessionType, CancellationToken cancellationToken = default)
    {
        var request = new byte[] { UdsServiceIds.DiagnosticSessionControl, sessionType };

        try
        {
            var response = await SendRequestAsync(request, cancellationToken);

            if (response.Length >= 2 && response[0] == UdsServiceIds.DiagnosticSessionControl + 0x40)
            {
                _currentSession = sessionType;
                _sessionActive = true;

                _logger?.LogInformation("Started session type 0x{SessionType:X2}", sessionType);
                return true;
            }

            return false;
        }
        catch (ProtocolException ex)
        {
            _logger?.LogError(ex, "Failed to start session 0x{SessionType:X2}", sessionType);
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task EndSessionAsync(CancellationToken cancellationToken = default)
    {
        StopHeartbeat();

        try
        {
            // Return to default session
            await StartSessionAsync((byte)SessionType.Default, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger?.LogWarning(ex, "Error ending session");
        }
        finally
        {
            _sessionActive = false;
            _currentSession = (byte)SessionType.Default;
        }
    }

    /// <inheritdoc/>
    public async Task SendTesterPresentAsync(bool suppressResponse = true, CancellationToken cancellationToken = default)
    {
        var subFunction = suppressResponse ? (byte)0x80 : (byte)0x00;
        var request = new byte[] { UdsServiceIds.TesterPresent, subFunction };

        try
        {
            if (suppressResponse)
            {
                await _transport!.SendAsync(request, cancellationToken);
            }
            else
            {
                await SendRequestAsync(request, cancellationToken);
            }
        }
        catch (Exception ex)
        {
            _logger?.LogDebug(ex, "TesterPresent failed");
        }
    }

    /// <inheritdoc/>
    public void StartHeartbeat(int intervalMs = 2000)
    {
        StopHeartbeat();

        _heartbeatCts = new CancellationTokenSource();
        _heartbeatTask = Task.Run(async () =>
        {
            while (!_heartbeatCts.Token.IsCancellationRequested)
            {
                try
                {
                    await Task.Delay(intervalMs, _heartbeatCts.Token);
                    await SendTesterPresentAsync(true, _heartbeatCts.Token);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger?.LogDebug(ex, "Heartbeat error");
                }
            }
        }, _heartbeatCts.Token);

        _logger?.LogDebug("Started TesterPresent heartbeat every {Interval}ms", intervalMs);
    }

    /// <inheritdoc/>
    public void StopHeartbeat()
    {
        if (_heartbeatCts != null)
        {
            _heartbeatCts.Cancel();
            
            // Wait for task with timeout, but don't block indefinitely
            if (_heartbeatTask != null)
            {
                try
                {
                    // Use Task.WaitAsync for timeout (doesn't block thread pool)
                    if (!_heartbeatTask.Wait(TimeSpan.FromMilliseconds(1000)))
                    {
                        _logger?.LogWarning("Heartbeat task did not stop within timeout");
                    }
                }
                catch (AggregateException) { }
                catch (ObjectDisposedException) { }
            }

            _heartbeatCts.Dispose();
            _heartbeatCts = null;
            _heartbeatTask = null;

            _logger?.LogDebug("Stopped TesterPresent heartbeat");
        }
    }

    #region UDS Service Methods

    /// <summary>
    /// Reads data by identifier (Service 0x22).
    /// </summary>
    /// <param name="dataIdentifier">The DID to read.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The data bytes (without service ID and DID).</returns>
    public async Task<byte[]> ReadDataByIdentifierAsync(ushort dataIdentifier, CancellationToken cancellationToken = default)
    {
        var request = new byte[]
        {
            UdsServiceIds.ReadDataByIdentifier,
            (byte)(dataIdentifier >> 8),
            (byte)(dataIdentifier & 0xFF)
        };

        var response = await SendRequestAsync(request, cancellationToken);

        // Response: [SID+0x40] [DID High] [DID Low] [Data...]
        if (response.Length <= 3)
        {
            return Array.Empty<byte>();
        }

        var data = new byte[response.Length - 3];
        Array.Copy(response, 3, data, 0, data.Length);
        return data;
    }

    /// <summary>
    /// Reads the VIN (0xF190).
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The VIN string.</returns>
    public async Task<string> ReadVinAsync(CancellationToken cancellationToken = default)
    {
        var data = await ReadDataByIdentifierAsync(0xF190, cancellationToken);
        return System.Text.Encoding.ASCII.GetString(data).TrimEnd('\0');
    }

    /// <summary>
    /// Reads DTCs by status mask (Service 0x19, SubFunction 0x02).
    /// </summary>
    /// <param name="statusMask">DTC status mask.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of DTC bytes (3 bytes per DTC: 2 for code, 1 for status).</returns>
    public async Task<List<(byte[] DtcBytes, byte Status)>> ReadDtcByStatusMaskAsync(
        byte statusMask = 0xFF,
        CancellationToken cancellationToken = default)
    {
        var request = new byte[]
        {
            UdsServiceIds.ReadDTCInformation,
            0x02, // SubFunction: reportDTCByStatusMask
            statusMask
        };

        var response = await SendRequestAsync(request, cancellationToken);

        var dtcs = new List<(byte[] DtcBytes, byte Status)>();

        // Response: [SID+0x40] [SubFunc] [StatusAvailabilityMask] [DTC1 High] [DTC1 Mid] [DTC1 Low] [Status1] ...
        if (response.Length <= 3)
        {
            return dtcs;
        }

        for (int i = 3; i + 3 < response.Length; i += 4)
        {
            var dtcBytes = new byte[] { response[i], response[i + 1], response[i + 2] };
            var status = response[i + 3];
            dtcs.Add((dtcBytes, status));
        }

        return dtcs;
    }

    /// <summary>
    /// Clears DTCs (Service 0x14).
    /// </summary>
    /// <param name="groupOfDtc">Group to clear (0xFFFFFF for all).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    public async Task ClearDtcAsync(uint groupOfDtc = 0xFFFFFF, CancellationToken cancellationToken = default)
    {
        var request = new byte[]
        {
            UdsServiceIds.ClearDiagnosticInformation,
            (byte)((groupOfDtc >> 16) & 0xFF),
            (byte)((groupOfDtc >> 8) & 0xFF),
            (byte)(groupOfDtc & 0xFF)
        };

        await SendRequestAsync(request, cancellationToken);
        _logger?.LogInformation("Cleared DTCs for group 0x{Group:X6}", groupOfDtc);
    }

    /// <summary>
    /// Performs ECU Reset (Service 0x11).
    /// </summary>
    /// <param name="resetType">Reset type (0x01 = hard, 0x02 = key off/on, 0x03 = soft).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    public async Task EcuResetAsync(byte resetType = 0x01, CancellationToken cancellationToken = default)
    {
        var request = new byte[] { UdsServiceIds.EcuReset, resetType };
        await SendRequestAsync(request, cancellationToken);
        _logger?.LogInformation("ECU reset type 0x{ResetType:X2} requested", resetType);
    }

    #endregion

    private static bool IsRetryableNrc(byte? nrc)
    {
        return nrc switch
        {
            NrcCodes.BusyRepeatRequest => true,
            NrcCodes.ResponsePending => true,
            NrcCodes.ServiceNotSupportedInActiveSession => true,
            _ => false
        };
    }

    private static string GetNrcDescription(byte nrc)
    {
        return NrcCodes.GetDescription(nrc);
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
        {
            throw new ObjectDisposedException(nameof(UdsClient));
        }
    }

    private void EnsureInitialized()
    {
        if (_transport == null)
        {
            throw new InvalidOperationException("UDS client not initialized. Call InitializeAsync first.");
        }
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_disposed) return;

        StopHeartbeat();
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}
