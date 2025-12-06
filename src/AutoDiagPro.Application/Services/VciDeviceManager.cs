// File: AutoDiagPro.Application/Services/VciDeviceManager.cs

namespace AutoDiagPro.Application.Services;

using AutoDiagPro.Core.Interfaces;
using AutoDiagPro.Communication.VCI;
using AutoDiagPro.Communication.J2534;
using Microsoft.Extensions.Logging;

/// <summary>
/// Manages VCI device discovery and lifecycle.
/// </summary>
public class VciDeviceManager : IDisposable
{
    private readonly ILogger<VciDeviceManager>? _logger;
    private readonly ILoggerFactory? _loggerFactory;
    private readonly List<IVciDevice> _discoveredDevices = new();
    private bool _disposed;

    /// <summary>
    /// Gets the discovered VCI devices.
    /// </summary>
    public IReadOnlyList<IVciDevice> Devices => _discoveredDevices;

    /// <summary>
    /// Gets a value indicating whether devices have been scanned.
    /// </summary>
    public bool HasScanned { get; private set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="VciDeviceManager"/> class.
    /// </summary>
    /// <param name="loggerFactory">Logger factory for creating device loggers.</param>
    /// <param name="logger">Optional logger.</param>
    public VciDeviceManager(
        ILoggerFactory? loggerFactory = null,
        ILogger<VciDeviceManager>? logger = null)
    {
        _loggerFactory = loggerFactory;
        _logger = logger;
    }

    /// <summary>
    /// Scans for available J2534 VCI devices on the system.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Collection of discovered devices.</returns>
    public async Task<IReadOnlyList<IVciDevice>> ScanForDevicesAsync(CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();

        _logger?.LogInformation("Scanning for J2534 devices...");

        // Clear previous devices
        foreach (var device in _discoveredDevices)
        {
            try
            {
                device.Dispose();
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "Error disposing device during rescan");
            }
        }
        _discoveredDevices.Clear();

        // Scan registry for J2534 devices using VciManager
        var vciManager = new VciManager(_loggerFactory?.CreateLogger<VciManager>());
        var deviceInfos = await Task.Run(() => vciManager.ScanForDevices(), cancellationToken);

        foreach (var info in deviceInfos)
        {
            try
            {
                var deviceLogger = _loggerFactory?.CreateLogger<J2534Device>();
                var device = new J2534Device(info, deviceLogger);
                _discoveredDevices.Add(device);

                _logger?.LogDebug("Found device: {DeviceName} ({Vendor})", info.Name, info.Vendor);
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "Error creating device for {DeviceName}", info.Name);
            }
        }

        HasScanned = true;
        _logger?.LogInformation("Found {Count} J2534 devices", _discoveredDevices.Count);

        return _discoveredDevices;
    }

    /// <summary>
    /// Gets a device by its ID.
    /// </summary>
    /// <param name="deviceId">The device ID.</param>
    /// <returns>The device, or null if not found.</returns>
    public IVciDevice? GetDeviceById(string deviceId)
    {
        return _discoveredDevices.FirstOrDefault(d => d.DeviceId == deviceId);
    }

    /// <summary>
    /// Gets a device by its name.
    /// </summary>
    /// <param name="deviceName">The device name.</param>
    /// <returns>The device, or null if not found.</returns>
    public IVciDevice? GetDeviceByName(string deviceName)
    {
        return _discoveredDevices.FirstOrDefault(d => 
            d.DeviceName.Equals(deviceName, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Opens a device for use.
    /// </summary>
    /// <param name="device">The device to open.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if opened successfully.</returns>
    public async Task<bool> OpenDeviceAsync(IVciDevice device, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();

        if (device == null)
            throw new ArgumentNullException(nameof(device));

        if (device.IsOpen)
        {
            _logger?.LogDebug("Device {DeviceName} is already open", device.DeviceName);
            return true;
        }

        try
        {
            var result = await device.OpenAsync(cancellationToken);
            _logger?.LogInformation("Opened device: {DeviceName} (Firmware: {Firmware})",
                device.DeviceName, device.FirmwareVersion ?? "Unknown");
            return result;
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Failed to open device: {DeviceName}", device.DeviceName);
            throw;
        }
    }

    /// <summary>
    /// Closes a device.
    /// </summary>
    /// <param name="device">The device to close.</param>
    public async Task CloseDeviceAsync(IVciDevice device)
    {
        if (device == null || !device.IsOpen)
            return;

        try
        {
            await device.CloseAsync();
            _logger?.LogInformation("Closed device: {DeviceName}", device.DeviceName);
        }
        catch (Exception ex)
        {
            _logger?.LogWarning(ex, "Error closing device: {DeviceName}", device.DeviceName);
        }
    }

    /// <summary>
    /// Closes all open devices.
    /// </summary>
    public async Task CloseAllDevicesAsync()
    {
        foreach (var device in _discoveredDevices.Where(d => d.IsOpen))
        {
            await CloseDeviceAsync(device);
        }
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
        {
            throw new ObjectDisposedException(nameof(VciDeviceManager));
        }
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_disposed) return;

        foreach (var device in _discoveredDevices)
        {
            try
            {
                device.Dispose();
            }
            catch { }
        }
        _discoveredDevices.Clear();

        _disposed = true;
        GC.SuppressFinalize(this);
    }
}
