// File: AutoDiagPro.Communication/Transport/IsoTpTransport.cs

namespace AutoDiagPro.Communication.Transport;

using AutoDiagPro.Core.Interfaces;
using AutoDiagPro.Core.Exceptions;
using AutoDiagPro.Communication.J2534;
using AutoDiagPro.Communication.J2534.Native;

/// <summary>
/// ISO 15765-2 (ISO-TP) transport layer implementation.
/// Handles message segmentation and reassembly for CAN-based diagnostics.
/// </summary>
public class IsoTpTransport : ITransportLayer
{
    private readonly J2534Channel _channel;
    private bool _disposed;

    private byte _blockSize = 0;        // 0 = no limit
    private byte _separationTime = 0;   // STmin in ms
    private uint? _filterId;

    /// <inheritdoc/>
    public int MaxPayloadSize => 4095; // ISO-TP max

    /// <inheritdoc/>
    public bool IsConnected => _channel?.IsConnected ?? false;

    /// <inheritdoc/>
    public uint SourceAddress { get; set; } = 0x7E0; // Default tester ID

    /// <inheritdoc/>
    public uint TargetAddress { get; set; } = 0x7E8; // Default ECU ID

    /// <inheritdoc/>
    public event EventHandler<byte[]>? DataReceived;

    /// <summary>
    /// Initializes a new instance of the <see cref="IsoTpTransport"/> class.
    /// </summary>
    /// <param name="channel">The J2534 channel to use.</param>
    public IsoTpTransport(J2534Channel channel)
    {
        _channel = channel ?? throw new ArgumentNullException(nameof(channel));
    }

    /// <inheritdoc/>
    public async Task InitializeAsync(IChannel channel, CancellationToken cancellationToken = default)
    {
        if (channel is not J2534Channel j2534Channel)
        {
            throw new ArgumentException("IsoTpTransport requires a J2534Channel", nameof(channel));
        }

        // Validate the provided channel matches our internal channel
        if (j2534Channel != _channel)
        {
            throw new ArgumentException("Provided channel does not match the channel this transport was created with", nameof(channel));
        }

        // Set up the flow control filter
        if (_channel.J2534ProtocolId == J2534Native.ISO15765)
        {
            _filterId = await _channel.SetupIsoTpFilterAsync(SourceAddress, TargetAddress);
        }
    }

    /// <inheritdoc/>
    public async Task<byte[]> SendAndReceiveAsync(byte[] data, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        EnsureConnected();

        if (data == null || data.Length == 0)
        {
            throw new ArgumentException("Data cannot be null or empty", nameof(data));
        }

        // For ISO15765, the J2534 driver handles segmentation automatically
        // Build the message with CAN ID + data
        var message = BuildIsoTpMessage(data);

        try
        {
            var response = await _channel.SendAndReceiveAsync(message, 5000, cancellationToken);
            
            // Extract the data portion (skip CAN ID bytes if present)
            return ExtractIsoTpData(response);
        }
        catch (CommunicationException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new CommunicationException("ISO-TP communication error", "SendAndReceive", ex);
        }
    }

    /// <inheritdoc/>
    public async Task SendAsync(byte[] data, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        EnsureConnected();

        if (data == null || data.Length == 0)
        {
            throw new ArgumentException("Data cannot be null or empty", nameof(data));
        }

        var message = BuildIsoTpMessage(data);
        await _channel.SendAsync(message, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<byte[]> ReceiveAsync(int timeoutMs = 5000, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        EnsureConnected();

        // For ISO-TP, receive is typically part of SendAndReceive
        // This method can be used for unsolicited messages
        var startTime = DateTime.UtcNow;
        var timeout = TimeSpan.FromMilliseconds(timeoutMs);

        while (DateTime.UtcNow - startTime < timeout)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                // Use channel's ReceiveAsync for unsolicited messages
                var response = await _channel.ReceiveAsync(100, cancellationToken);
                
                if (response.Length > 0)
                {
                    return ExtractIsoTpData(response);
                }
            }
            catch (CommunicationException)
            {
                // Timeout is expected, continue waiting
            }

            await Task.Delay(10, cancellationToken);
        }

        throw new CommunicationException("Receive timeout", "Receive", timeoutMs);
    }

    /// <inheritdoc/>
    public void SetBlockSize(byte blockSize)
    {
        _blockSize = blockSize;
        // For J2534 ISO15765, block size is handled by the driver
    }

    /// <inheritdoc/>
    public void SetSeparationTime(byte stMin)
    {
        _separationTime = stMin;
        // For J2534 ISO15765, STmin is handled by the driver
    }

    /// <inheritdoc/>
    public async Task ClearReceiveBufferAsync()
    {
        if (_channel != null && _channel.IsConnected)
        {
            // Clear is done through the channel's internal wrapper
            // For now, just wait a bit for buffers to flush
            await Task.Delay(10);
        }
    }

    /// <summary>
    /// Sets up the ISO-TP addressing.
    /// </summary>
    /// <param name="txId">Transmit CAN ID.</param>
    /// <param name="rxId">Receive CAN ID.</param>
    public async Task SetAddressingAsync(uint txId, uint rxId)
    {
        SourceAddress = txId;
        TargetAddress = rxId;

        // Update filter if already connected
        if (_channel.IsConnected && _filterId.HasValue)
        {
            await _channel.StopFilterAsync(_filterId.Value);
            _filterId = await _channel.SetupIsoTpFilterAsync(txId, rxId);
        }
    }

    private byte[] BuildIsoTpMessage(byte[] data)
    {
        // For ISO15765, prepend the CAN ID (4 bytes, big-endian)
        var message = new byte[4 + data.Length];
        
        // Write source address as big-endian
        message[0] = (byte)((SourceAddress >> 24) & 0xFF);
        message[1] = (byte)((SourceAddress >> 16) & 0xFF);
        message[2] = (byte)((SourceAddress >> 8) & 0xFF);
        message[3] = (byte)(SourceAddress & 0xFF);
        
        Array.Copy(data, 0, message, 4, data.Length);
        
        return message;
    }

    private static byte[] ExtractIsoTpData(byte[] response)
    {
        if (response == null || response.Length <= 4)
        {
            return Array.Empty<byte>();
        }

        // Skip the 4-byte CAN ID prefix
        var data = new byte[response.Length - 4];
        Array.Copy(response, 4, data, 0, data.Length);
        return data;
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
        {
            throw new ObjectDisposedException(nameof(IsoTpTransport));
        }
    }

    private void EnsureConnected()
    {
        if (!IsConnected)
        {
            throw new InvalidOperationException("Transport is not connected");
        }
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_disposed) return;

        _disposed = true;
        // Don't dispose the channel - it's owned by the caller
        GC.SuppressFinalize(this);
    }
}
