// File: AutoDiagPro.Communication/J2534/J2534Device.cs

namespace AutoDiagPro.Communication.J2534;

using AutoDiagPro.Core.Interfaces;
using AutoDiagPro.Core.Enums;
using AutoDiagPro.Core.Exceptions;
using AutoDiagPro.Core.Events;
using AutoDiagPro.Communication.VCI;
using Microsoft.Extensions.Logging;

/// <summary>
/// Represents a J2534 VCI device implementing the IVciDevice interface.
/// Wraps the low-level J2534Wrapper to provide a high-level device abstraction.
/// </summary>
public sealed class J2534Device : IVciDevice
{
    private readonly J2534Wrapper _wrapper;
    private readonly VciDeviceInfo _deviceInfo;
    private readonly ILogger<J2534Device>? _logger;
    private readonly List<J2534Channel> _channels = new();

    private uint _deviceId;
    private bool _isOpen;
    private bool _disposed;

    private string? _firmwareVersion;
    private string? _dllVersion;
    private string? _apiVersion;

    /// <inheritdoc/>
    public string DeviceId => _deviceInfo.RegistryKeyName;

    /// <inheritdoc/>
    public string DeviceName => _deviceInfo.Name;

    /// <inheritdoc/>
    public string Manufacturer => _deviceInfo.Vendor;

    /// <inheritdoc/>
    public bool IsOpen => _isOpen;

    /// <inheritdoc/>
    public bool IsConnected => _isOpen && _channels.Any(c => c.IsConnected);

    /// <inheritdoc/>
    public string? FirmwareVersion => _firmwareVersion;

    /// <inheritdoc/>
    public string? ApiVersion => _apiVersion;

    /// <summary>
    /// Gets the DLL version.
    /// </summary>
    public string? DllVersion => _dllVersion;

    /// <summary>
    /// Gets the native device ID (J2534 handle).
    /// </summary>
    public uint NativeDeviceId => _deviceId;

    /// <inheritdoc/>
    public event EventHandler<ConnectionStateChangedEventArgs>? ConnectionStateChanged;

    /// <summary>
    /// Initializes a new instance of the <see cref="J2534Device"/> class.
    /// </summary>
    /// <param name="deviceInfo">Device information from registry.</param>
    /// <param name="logger">Optional logger.</param>
    public J2534Device(VciDeviceInfo deviceInfo, ILogger<J2534Device>? logger = null)
    {
        _deviceInfo = deviceInfo ?? throw new ArgumentNullException(nameof(deviceInfo));
        _logger = logger;
        _wrapper = new J2534Wrapper(null); // TODO: Add logger support
    }

    /// <inheritdoc/>
    public async Task<bool> OpenAsync(CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();

        if (_isOpen)
        {
            _logger?.LogWarning("Device already open: {DeviceName}", DeviceName);
            return true;
        }

        var previousState = DiagnosticState.Disconnected;

        try
        {
            OnConnectionStateChanged(previousState, DiagnosticState.Connecting);

            // Load the J2534 DLL
            await Task.Run(() =>
            {
                _wrapper.LoadLibrary(_deviceInfo.FunctionLibrary);
            }, cancellationToken);

            // Open the device
            await Task.Run(() =>
            {
                _deviceId = _wrapper.Open();
            }, cancellationToken);

            // Read version info
            await Task.Run(() =>
            {
                try
                {
                    var versions = _wrapper.ReadVersion(_deviceId);
                    _firmwareVersion = versions.Firmware;
                    _dllVersion = versions.Dll;
                    _apiVersion = versions.Api;
                }
                catch (Exception ex)
                {
                    _logger?.LogWarning(ex, "Failed to read version info");
                }
            }, cancellationToken);

            _isOpen = true;
            OnConnectionStateChanged(DiagnosticState.Connecting, DiagnosticState.Connected);

            _logger?.LogInformation("Opened J2534 device: {DeviceName} (Firmware: {Firmware})",
                DeviceName, _firmwareVersion ?? "Unknown");

            return true;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Failed to open device: {DeviceName}", DeviceName);
            OnConnectionStateChanged(DiagnosticState.Connecting, DiagnosticState.Error);
            throw new VciException($"Failed to open device: {DeviceName}", ex);
        }
    }

    /// <inheritdoc/>
    public async Task<bool> CloseAsync()
    {
        if (!_isOpen)
        {
            return true;
        }

        var previousState = IsConnected ? DiagnosticState.Connected : DiagnosticState.Disconnected;

        try
        {
            OnConnectionStateChanged(previousState, DiagnosticState.Disconnecting);

            // Close all channels
            foreach (var channel in _channels.ToList())
            {
                try
                {
                    await channel.DisconnectAsync();
                    channel.Dispose();
                }
                catch (Exception ex)
                {
                    _logger?.LogWarning(ex, "Error closing channel {ChannelId}", channel.ChannelId);
                }
            }
            _channels.Clear();

            // Close device
            await Task.Run(() =>
            {
                _wrapper.Close(_deviceId);
            });

            // Unload library
            _wrapper.UnloadLibrary();

            _isOpen = false;
            _deviceId = 0;

            OnConnectionStateChanged(DiagnosticState.Disconnecting, DiagnosticState.Disconnected);

            _logger?.LogInformation("Closed J2534 device: {DeviceName}", DeviceName);
            return true;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error closing device: {DeviceName}", DeviceName);
            OnConnectionStateChanged(DiagnosticState.Disconnecting, DiagnosticState.Error);
            return false;
        }
    }

    /// <inheritdoc/>
    public async Task<double> ReadBatteryVoltageAsync(CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        EnsureOpen();

        return await Task.Run(() => _wrapper.ReadBatteryVoltage(_deviceId), cancellationToken);
    }

    /// <inheritdoc/>
    public IReadOnlyCollection<ProtocolType> GetSupportedProtocols()
    {
        var protocols = new List<ProtocolType>();

        foreach (var protocol in _deviceInfo.SupportedProtocols)
        {
            var mapped = protocol.ToUpperInvariant() switch
            {
                "CAN" => ProtocolType.CAN,
                "ISO15765" => ProtocolType.ISO15765,
                "ISO14230" or "KWP2000" => ProtocolType.KWP2000,
                "ISO9141" => ProtocolType.ISO9141,
                "J1850VPW" => ProtocolType.J1850VPW,
                "J1850PWM" => ProtocolType.J1850PWM,
                _ => ProtocolType.Unknown
            };

            if (mapped != ProtocolType.Unknown && !protocols.Contains(mapped))
            {
                protocols.Add(mapped);
            }
        }

        // Always assume UDS and OBD2 are supported if ISO15765/CAN is supported
        if (protocols.Contains(ProtocolType.ISO15765) || protocols.Contains(ProtocolType.CAN))
        {
            if (!protocols.Contains(ProtocolType.UDS)) protocols.Add(ProtocolType.UDS);
            if (!protocols.Contains(ProtocolType.OBD2)) protocols.Add(ProtocolType.OBD2);
        }

        return protocols;
    }

    /// <inheritdoc/>
    public async Task<IChannel> CreateChannelAsync(
        ProtocolType protocol,
        uint baudRate,
        uint flags = 0,
        CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        EnsureOpen();

        var j2534ProtocolId = MapProtocolToJ2534(protocol);
        
        var channel = new J2534Channel(_wrapper, _deviceId, j2534ProtocolId, baudRate, flags);
        
        await channel.ConnectAsync(cancellationToken);
        
        _channels.Add(channel);

        _logger?.LogDebug("Created channel for protocol {Protocol} at {BaudRate} baud",
            protocol, baudRate);

        return channel;
    }

    private static uint MapProtocolToJ2534(ProtocolType protocol)
    {
        return protocol switch
        {
            ProtocolType.J1850VPW => Native.J2534Native.J1850VPW,
            ProtocolType.J1850PWM => Native.J2534Native.J1850PWM,
            ProtocolType.ISO9141 => Native.J2534Native.ISO9141,
            ProtocolType.KWP2000 => Native.J2534Native.ISO14230,
            ProtocolType.CAN => Native.J2534Native.CAN,
            ProtocolType.ISO15765 or ProtocolType.UDS or ProtocolType.OBD2 => Native.J2534Native.ISO15765,
            _ => throw new ArgumentException($"Unsupported protocol: {protocol}", nameof(protocol))
        };
    }

    private void OnConnectionStateChanged(DiagnosticState previousState, DiagnosticState newState, ProtocolType? protocol = null)
    {
        ConnectionStateChanged?.Invoke(this, new ConnectionStateChangedEventArgs(
            previousState, newState, protocol, DeviceName));
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
        {
            throw new ObjectDisposedException(nameof(J2534Device));
        }
    }

    private void EnsureOpen()
    {
        if (!_isOpen)
        {
            throw new InvalidOperationException("Device is not open. Call OpenAsync first.");
        }
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_disposed) return;

        try
        {
            // Close all channels synchronously
            foreach (var channel in _channels.ToList())
            {
                try
                {
                    channel.Dispose();
                }
                catch (Exception ex)
                {
                    _logger?.LogWarning(ex, "Error closing channel during dispose");
                }
            }
            _channels.Clear();

            // Close device
            if (_isOpen && _deviceId != 0)
            {
                try
                {
                    _wrapper.Close(_deviceId);
                }
                catch (Exception ex)
                {
                    _logger?.LogWarning(ex, "Error closing device during dispose");
                }
            }

            // Unload library
            _wrapper.UnloadLibrary();
            _isOpen = false;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error during dispose");
        }

        _wrapper.Dispose();
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}
