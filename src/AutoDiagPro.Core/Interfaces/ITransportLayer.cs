// File: AutoDiagPro.Core/Interfaces/ITransportLayer.cs

namespace AutoDiagPro.Core.Interfaces;

/// <summary>
/// Interface for transport layer abstraction (ISO-TP, K-Line, etc.).
/// Handles message segmentation and reassembly for large payloads.
/// </summary>
public interface ITransportLayer : IDisposable
{
    /// <summary>
    /// Gets the maximum transmission unit (MTU) for this transport.
    /// </summary>
    int MaxPayloadSize { get; }

    /// <summary>
    /// Gets a value indicating whether the transport is connected.
    /// </summary>
    bool IsConnected { get; }

    /// <summary>
    /// Gets or sets the source address.
    /// </summary>
    uint SourceAddress { get; set; }

    /// <summary>
    /// Gets or sets the target address.
    /// </summary>
    uint TargetAddress { get; set; }

    /// <summary>
    /// Initializes the transport with the specified channel.
    /// </summary>
    /// <param name="channel">The VCI channel to use.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task InitializeAsync(IChannel channel, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends data and waits for a response.
    /// </summary>
    /// <param name="data">The data to send.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The response data.</returns>
    Task<byte[]> SendAndReceiveAsync(byte[] data, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends data without waiting for a response.
    /// </summary>
    /// <param name="data">The data to send.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task SendAsync(byte[] data, CancellationToken cancellationToken = default);

    /// <summary>
    /// Receives data with timeout.
    /// </summary>
    /// <param name="timeoutMs">Timeout in milliseconds.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The received data.</returns>
    Task<byte[]> ReceiveAsync(int timeoutMs = 5000, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets the block size for flow control (ISO-TP BS parameter).
    /// </summary>
    /// <param name="blockSize">Block size (0 = no limit).</param>
    void SetBlockSize(byte blockSize);

    /// <summary>
    /// Sets the separation time for flow control (ISO-TP STmin parameter).
    /// </summary>
    /// <param name="stMin">Separation time in milliseconds or microseconds.</param>
    void SetSeparationTime(byte stMin);

    /// <summary>
    /// Clears the receive buffer.
    /// </summary>
    Task ClearReceiveBufferAsync();

    /// <summary>
    /// Event raised when data is received.
    /// </summary>
    event EventHandler<byte[]>? DataReceived;
}
