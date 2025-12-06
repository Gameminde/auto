// File: AutoDiagPro.Core/Interfaces/IDiagnosticProtocol.cs

namespace AutoDiagPro.Core.Interfaces;

/// <summary>
/// Interface for diagnostic protocol abstraction (UDS, KWP2000, OBD-II).
/// Provides a common interface for sending diagnostic requests and receiving responses.
/// </summary>
public interface IDiagnosticProtocol : IDisposable
{
    /// <summary>
    /// Gets the protocol type.
    /// </summary>
    Enums.ProtocolType ProtocolType { get; }

    /// <summary>
    /// Gets or sets the source address (Tester address).
    /// </summary>
    byte SourceAddress { get; set; }

    /// <summary>
    /// Gets or sets the target address (ECU address).
    /// </summary>
    byte TargetAddress { get; set; }

    /// <summary>
    /// Gets or sets the response timeout in milliseconds.
    /// </summary>
    int ResponseTimeoutMs { get; set; }

    /// <summary>
    /// Gets a value indicating whether a diagnostic session is active.
    /// </summary>
    bool IsSessionActive { get; }

    /// <summary>
    /// Gets the current diagnostic session type.
    /// </summary>
    byte CurrentSession { get; }

    /// <summary>
    /// Initializes the protocol with the specified transport layer.
    /// </summary>
    /// <param name="transport">The transport layer to use.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task InitializeAsync(ITransportLayer transport, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a diagnostic request and waits for the response.
    /// </summary>
    /// <param name="request">The request bytes (service ID + data).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The response bytes.</returns>
    Task<byte[]> SendRequestAsync(byte[] request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a diagnostic request with automatic retry on specific NRC codes.
    /// </summary>
    /// <param name="request">The request bytes.</param>
    /// <param name="maxRetries">Maximum number of retries.</param>
    /// <param name="retryDelayMs">Delay between retries in milliseconds.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The response bytes.</returns>
    Task<byte[]> SendRequestWithRetryAsync(
        byte[] request,
        int maxRetries = 3,
        int retryDelayMs = 100,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Starts a diagnostic session (Service 0x10).
    /// </summary>
    /// <param name="sessionType">The session type to start.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if the session was started successfully.</returns>
    Task<bool> StartSessionAsync(byte sessionType, CancellationToken cancellationToken = default);

    /// <summary>
    /// Ends the current diagnostic session and returns to default session.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task EndSessionAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a TesterPresent message to keep the session alive.
    /// </summary>
    /// <param name="suppressResponse">Whether to suppress the positive response.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task SendTesterPresentAsync(bool suppressResponse = true, CancellationToken cancellationToken = default);

    /// <summary>
    /// Starts the automatic TesterPresent heartbeat.
    /// </summary>
    /// <param name="intervalMs">Interval between TesterPresent messages in milliseconds.</param>
    void StartHeartbeat(int intervalMs = 2000);

    /// <summary>
    /// Stops the automatic TesterPresent heartbeat.
    /// </summary>
    void StopHeartbeat();

    /// <summary>
    /// Event raised when a diagnostic response is received.
    /// </summary>
    event EventHandler<Events.DiagnosticEventArgs>? ResponseReceived;

    /// <summary>
    /// Event raised when a negative response is received.
    /// </summary>
    event EventHandler<Events.DiagnosticEventArgs>? NegativeResponseReceived;
}
