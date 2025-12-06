// File: AutoDiagPro.Core/Interfaces/IVciDevice.cs

namespace AutoDiagPro.Core.Interfaces;

/// <summary>
/// Interface for Vehicle Communication Interface (VCI) device abstraction.
/// Provides a common interface for different VCI hardware implementations (J2534, D-PDU, RP1210).
/// </summary>
public interface IVciDevice : IDisposable
{
    /// <summary>
    /// Gets the unique identifier for this device.
    /// </summary>
    string DeviceId { get; }

    /// <summary>
    /// Gets the display name of the device.
    /// </summary>
    string DeviceName { get; }

    /// <summary>
    /// Gets the manufacturer of the device.
    /// </summary>
    string Manufacturer { get; }

    /// <summary>
    /// Gets a value indicating whether the device is currently open.
    /// </summary>
    bool IsOpen { get; }

    /// <summary>
    /// Gets a value indicating whether the device is connected to a vehicle.
    /// </summary>
    bool IsConnected { get; }

    /// <summary>
    /// Gets the firmware version of the device.
    /// </summary>
    string? FirmwareVersion { get; }

    /// <summary>
    /// Gets the DLL/API version.
    /// </summary>
    string? ApiVersion { get; }

    /// <summary>
    /// Opens the VCI device for communication.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if the device was opened successfully.</returns>
    Task<bool> OpenAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Closes the VCI device.
    /// </summary>
    /// <returns>True if the device was closed successfully.</returns>
    Task<bool> CloseAsync();

    /// <summary>
    /// Reads the battery voltage from the OBD-II connector.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Battery voltage in volts.</returns>
    Task<double> ReadBatteryVoltageAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the supported protocols by this device.
    /// </summary>
    /// <returns>Collection of supported protocol types.</returns>
    IReadOnlyCollection<Enums.ProtocolType> GetSupportedProtocols();

    /// <summary>
    /// Creates a communication channel with the specified protocol.
    /// </summary>
    /// <param name="protocol">The protocol to use.</param>
    /// <param name="baudRate">The baud rate for the channel.</param>
    /// <param name="flags">Protocol-specific flags.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The created channel interface.</returns>
    Task<IChannel> CreateChannelAsync(
        Enums.ProtocolType protocol,
        uint baudRate,
        uint flags = 0,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Event raised when the connection state changes.
    event EventHandler<Events.ConnectionStateChangedEventArgs>? ConnectionStateChanged;
}

