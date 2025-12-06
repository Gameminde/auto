// File: AutoDiagPro.Communication/J2534/J2534Channel.cs

namespace AutoDiagPro.Communication.J2534;

using AutoDiagPro.Core.Interfaces;
using AutoDiagPro.Core.Enums;
using AutoDiagPro.Core.Exceptions;
using AutoDiagPro.Communication.J2534.Native;

/// <summary>
/// Represents a communication channel on a J2534 device.
/// Implements the IChannel interface for protocol-level communication.
/// </summary>
public sealed class J2534Channel : IChannel
{
    private readonly J2534Wrapper _wrapper;
    private readonly uint _deviceId;
    private readonly uint _protocolId;
    private readonly uint _baudRate;
    private readonly uint _flags;
    private readonly Dictionary<uint, uint> _activeFilters = new();

    private uint _channelId;
    private bool _isConnected;
    private bool _disposed;

    /// <inheritdoc/>
    public uint ChannelId => _channelId;

    /// <inheritdoc/>
    public ProtocolType Protocol => MapJ2534ToProtocol(_protocolId);

    /// <inheritdoc/>
    public bool IsConnected => _isConnected;

    /// <summary>
    /// Gets the J2534 protocol ID.
    /// </summary>
    public uint J2534ProtocolId => _protocolId;

    /// <summary>
    /// Gets the baud rate.
    /// </summary>
    public uint BaudRate => _baudRate;

    /// <summary>
    /// Initializes a new instance of the <see cref="J2534Channel"/> class.
    /// </summary>
    /// <param name="wrapper">J2534 wrapper instance.</param>
    /// <param name="deviceId">Device ID.</param>
    /// <param name="protocolId">J2534 protocol ID.</param>
    /// <param name="baudRate">Baud rate.</param>
    /// <param name="flags">Connection flags.</param>
    internal J2534Channel(J2534Wrapper wrapper, uint deviceId, uint protocolId, uint baudRate, uint flags)
    {
        _wrapper = wrapper ?? throw new ArgumentNullException(nameof(wrapper));
        _deviceId = deviceId;
        _protocolId = protocolId;
        _baudRate = baudRate;
        _flags = flags;
    }

    /// <inheritdoc/>
    public async Task<bool> ConnectAsync(CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();

        if (_isConnected)
        {
            return true;
        }

        try
        {
            _channelId = await Task.Run(() =>
                _wrapper.Connect(_deviceId, _protocolId, _flags, _baudRate), cancellationToken);

            _isConnected = true;
            return true;
        }
        catch (VciException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new VciException($"Failed to connect channel: {ex.Message}", ex);
        }
    }

    /// <inheritdoc/>
    public async Task<bool> DisconnectAsync()
    {
        if (!_isConnected)
        {
            return true;
        }

        try
        {
            // Clear all filters first
            await ClearFiltersAsync();

            await Task.Run(() => _wrapper.Disconnect(_channelId));
            
            _isConnected = false;
            _channelId = 0;
            
            return true;
        }
        catch (Exception)
        {
            _isConnected = false;
            return false;
        }
    }

    /// <inheritdoc/>
    public async Task<byte[]> SendAndReceiveAsync(
        byte[] message,
        int timeoutMs = 5000,
        CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        EnsureConnected();

        if (message == null || message.Length == 0)
        {
            throw new ArgumentException("Message cannot be null or empty", nameof(message));
        }

        // Clear RX buffer first
        await Task.Run(() => _wrapper.ClearRxBuffer(_channelId), cancellationToken);

        // Build and send message
        var txMsg = PASSTHRU_MSG.Create(_protocolId, message);
        
        await Task.Run(() => _wrapper.WriteMessages(_channelId, new[] { txMsg }, (uint)timeoutMs), cancellationToken);

        // Read response with timeout
        var startTime = DateTime.UtcNow;
        var timeout = TimeSpan.FromMilliseconds(timeoutMs);

        while (DateTime.UtcNow - startTime < timeout)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var responses = await Task.Run(() =>
                _wrapper.ReadMessages(_channelId, 100, 1), cancellationToken);

            if (responses.Length > 0)
            {
                // Filter out TX echo and loopback messages
                foreach (var response in responses)
                {
                    // Skip TX confirmation and loopback
                    if ((response.RxStatus & J2534Native.TX_MSG_TYPE) != 0 ||
                        (response.RxStatus & J2534Native.TX_DONE) != 0 ||
                        (response.RxStatus & J2534Native.START_OF_MESSAGE) != 0)
                    {
                        continue;
                    }

                    // Return first valid response
                    return response.GetData();
                }
            }

            // Brief delay before retry
            await Task.Delay(10, cancellationToken);
        }

        throw new CommunicationException("Response timeout", "SendAndReceive", timeoutMs);
    }

    /// <inheritdoc/>
    public async Task SendAsync(byte[] message, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        EnsureConnected();

        if (message == null || message.Length == 0)
        {
            throw new ArgumentException("Message cannot be null or empty", nameof(message));
        }

        var txMsg = PASSTHRU_MSG.Create(_protocolId, message);
        
        await Task.Run(() => _wrapper.WriteMessages(_channelId, new[] { txMsg }, 1000), cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<byte[]> ReceiveAsync(int timeoutMs = 1000, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        EnsureConnected();

        var startTime = DateTime.UtcNow;
        var timeout = TimeSpan.FromMilliseconds(timeoutMs);

        while (DateTime.UtcNow - startTime < timeout)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var responses = await Task.Run(() =>
                _wrapper.ReadMessages(_channelId, 100, 1), cancellationToken);

            if (responses.Length > 0)
            {
                // Filter out TX echo and loopback messages
                foreach (var response in responses)
                {
                    // Skip TX confirmation and loopback
                    if ((response.RxStatus & J2534Native.TX_MSG_TYPE) != 0 ||
                        (response.RxStatus & J2534Native.TX_DONE) != 0 ||
                        (response.RxStatus & J2534Native.START_OF_MESSAGE) != 0)
                    {
                        continue;
                    }

                    // Return first valid response
                    return response.GetData();
                }
            }

            // Brief delay before retry
            await Task.Delay(10, cancellationToken);
        }

        // Return empty if timeout (don't throw - this is for polling)
        return Array.Empty<byte>();
    }

    /// <inheritdoc/>
    public async Task<uint> StartFilterAsync(
        uint filterType,
        byte[] mask,
        byte[] pattern,
        byte[]? flowControl = null)
    {
        ThrowIfDisposed();
        EnsureConnected();

        var maskMsg = PASSTHRU_MSG.Create(_protocolId, mask);
        var patternMsg = PASSTHRU_MSG.Create(_protocolId, pattern);
        var flowMsg = flowControl != null ? PASSTHRU_MSG.Create(_protocolId, flowControl) : (PASSTHRU_MSG?)null;

        var filterId = await Task.Run(() =>
            _wrapper.StartMsgFilter(_channelId, filterType, maskMsg, patternMsg, flowMsg));

        _activeFilters[filterId] = filterType;
        return filterId;
    }

    /// <inheritdoc/>
    public async Task StopFilterAsync(uint filterId)
    {
        ThrowIfDisposed();
        EnsureConnected();

        await Task.Run(() => _wrapper.StopMsgFilter(_channelId, filterId));
        _activeFilters.Remove(filterId);
    }

    /// <inheritdoc/>
    public async Task ClearFiltersAsync()
    {
        if (!_isConnected)
        {
            return;
        }

        try
        {
            await Task.Run(() => _wrapper.ClearMsgFilters(_channelId));
            _activeFilters.Clear();
        }
        catch
        {
            // Ignore errors during cleanup
            _activeFilters.Clear();
        }
    }

    /// <inheritdoc/>
    public async Task SetConfigurationAsync(uint parameter, uint value)
    {
        ThrowIfDisposed();
        EnsureConnected();

        var configPtr = J2534Marshal.AllocateSConfigList(new[] { (parameter, value) });
        try
        {
            await Task.Run(() => _wrapper.Ioctl(_channelId, J2534Native.SET_CONFIG, configPtr));
        }
        finally
        {
            J2534Marshal.FreeSConfigList(configPtr);
        }
    }

    /// <inheritdoc/>
    public async Task<uint> GetConfigurationAsync(uint parameter)
    {
        ThrowIfDisposed();
        EnsureConnected();

        var configPtr = J2534Marshal.AllocateSConfigList(new[] { (parameter, 0u) });
        try
        {
            await Task.Run(() => _wrapper.Ioctl(_channelId, J2534Native.GET_CONFIG, configPtr));
            return J2534Marshal.ReadSConfigValue(configPtr, 0);
        }
        finally
        {
            J2534Marshal.FreeSConfigList(configPtr);
        }
    }

    /// <summary>
    /// Sets up a standard ISO 15765 (CAN with ISO-TP) flow control filter.
    /// </summary>
    /// <param name="txId">Transmit CAN ID (e.g., 0x7E0).</param>
    /// <param name="rxId">Receive CAN ID (e.g., 0x7E8).</param>
    /// <param name="extendedAddress">Optional extended address byte.</param>
    /// <returns>Filter ID.</returns>
    public async Task<uint> SetupIsoTpFilterAsync(uint txId, uint rxId, byte? extendedAddress = null)
    {
        ThrowIfDisposed();
        EnsureConnected();

        byte[] mask, pattern, flowControl;

        if (_protocolId == J2534Native.ISO15765)
        {
            // Standard 11-bit CAN IDs
            mask = new byte[] { 0xFF, 0xFF, 0xFF, 0xFF };
            pattern = BitConverter.GetBytes(rxId);
            if (BitConverter.IsLittleEndian) Array.Reverse(pattern);

            flowControl = BitConverter.GetBytes(txId);
            if (BitConverter.IsLittleEndian) Array.Reverse(flowControl);
        }
        else
        {
            throw new InvalidOperationException("ISO-TP filter only supported on ISO15765 channels");
        }

        return await StartFilterAsync(J2534Native.FLOW_CONTROL_FILTER, mask, pattern, flowControl);
    }

    private static ProtocolType MapJ2534ToProtocol(uint j2534Protocol)
    {
        return j2534Protocol switch
        {
            J2534Native.J1850VPW => ProtocolType.J1850VPW,
            J2534Native.J1850PWM => ProtocolType.J1850PWM,
            J2534Native.ISO9141 => ProtocolType.ISO9141,
            J2534Native.ISO14230 => ProtocolType.KWP2000,
            J2534Native.CAN => ProtocolType.CAN,
            J2534Native.ISO15765 => ProtocolType.ISO15765,
            _ => ProtocolType.Unknown
        };
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
        {
            throw new ObjectDisposedException(nameof(J2534Channel));
        }
    }

    private void EnsureConnected()
    {
        if (!_isConnected)
        {
            throw new InvalidOperationException("Channel is not connected. Call ConnectAsync first.");
        }
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_disposed) return;

        try
        {
            // Clear filters synchronously
            if (_isConnected)
            {
                try
                {
                    _wrapper.ClearMsgFilters(_channelId);
                }
                catch { }

                try
                {
                    _wrapper.Disconnect(_channelId);
                }
                catch { }
            }
            _activeFilters.Clear();
            _isConnected = false;
            _channelId = 0;
        }
        catch
        {
            // Ignore dispose errors
        }

        _disposed = true;
        GC.SuppressFinalize(this);
    }
}
