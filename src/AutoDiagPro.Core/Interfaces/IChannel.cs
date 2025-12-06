// File: AutoDiagPro.Core/Interfaces/IChannel.cs

namespace AutoDiagPro.Core.Interfaces;

/// <summary>
/// Interface for a communication channel on a VCI device.
/// </summary>
public interface IChannel : IDisposable
{
    /// <summary>
    /// Gets the channel identifier.
    /// </summary>
    uint ChannelId { get; }

    /// <summary>
    /// Gets the protocol type for this channel.
    /// </summary>
    Enums.ProtocolType Protocol { get; }

    /// <summary>
    /// Gets a value indicating whether the channel is connected.
    /// </summary>
    bool IsConnected { get; }

    /// <summary>
    /// Connects the channel.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if connected successfully.</returns>
    Task<bool> ConnectAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Disconnects the channel.
    /// </summary>
    /// <returns>True if disconnected successfully.</returns>
    Task<bool> DisconnectAsync();

    /// <summary>
    /// Sends a message and waits for a response.
    /// </summary>
    /// <param name="message">The message to send.</param>
    /// <param name="timeoutMs">Response timeout in milliseconds.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The response message bytes.</returns>
    Task<byte[]> SendAndReceiveAsync(
        byte[] message,
        int timeoutMs = 5000,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a message without waiting for a response.
    /// </summary>
    /// <param name="message">The message to send.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task SendAsync(byte[] message, CancellationToken cancellationToken = default);

    /// <summary>
    /// Receives a message without sending a request (for unsolicited messages).
    /// </summary>
    /// <param name="timeoutMs">Receive timeout in milliseconds.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The received message bytes, or empty if timeout.</returns>
    Task<byte[]> ReceiveAsync(int timeoutMs = 1000, CancellationToken cancellationToken = default);

    /// <summary>
    /// Starts a message filter.
    /// </summary>
    /// <param name="filterType">Type of filter.</param>
    /// <param name="mask">Mask bytes.</param>
    /// <param name="pattern">Pattern bytes.</param>
    /// <param name="flowControl">Flow control bytes (for ISO-TP).</param>
    /// <returns>Filter identifier.</returns>
    Task<uint> StartFilterAsync(
        uint filterType,
        byte[] mask,
        byte[] pattern,
        byte[]? flowControl = null);

    /// <summary>
    /// Stops a message filter.
    /// </summary>
    /// <param name="filterId">The filter identifier to stop.</param>
    Task StopFilterAsync(uint filterId);

    /// <summary>
    /// Clears all message filters.
    /// </summary>
    Task ClearFiltersAsync();

    /// <summary>
    /// Sets a channel configuration parameter.
    /// </summary>
    /// <param name="parameter">Parameter identifier.</param>
    /// <param name="value">Parameter value.</param>
    Task SetConfigurationAsync(uint parameter, uint value);

    /// <summary>
    /// Gets a channel configuration parameter.
    /// </summary>
    /// <param name="parameter">Parameter identifier.</param>
    /// <returns>Parameter value.</returns>
    Task<uint> GetConfigurationAsync(uint parameter);
}
