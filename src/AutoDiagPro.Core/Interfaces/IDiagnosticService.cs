// File: AutoDiagPro.Core/Interfaces/IDiagnosticService.cs

namespace AutoDiagPro.Core.Interfaces;

/// <summary>
/// Interface for the main diagnostic service.
/// Orchestrates diagnostic operations across the application.
/// </summary>
public interface IDiagnosticService
{
    /// <summary>
    /// Gets the current connection state.
    /// </summary>
    Enums.DiagnosticState CurrentState { get; }

    /// <summary>
    /// Gets the currently connected vehicle information.
    /// </summary>
    Entities.Vehicle? CurrentVehicle { get; }

    /// <summary>
    /// Gets the active VCI device.
    /// </summary>
    IVciDevice? ActiveDevice { get; }

    /// <summary>
    /// Gets a value indicating whether connected to a vehicle.
    /// </summary>
    bool IsConnected { get; }

    /// <summary>
    /// Connects to a vehicle using the specified VCI device.
    /// </summary>
    /// <param name="device">The VCI device to use.</param>
    /// <param name="protocol">The protocol to use.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if connection was successful.</returns>
    Task<bool> ConnectAsync(
        IVciDevice device,
        Enums.ProtocolType protocol,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Disconnects from the current vehicle.
    /// </summary>
    Task DisconnectAsync();

    /// <summary>
    /// Reads all DTCs from the connected vehicle.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Collection of DTCs.</returns>
    Task<IReadOnlyList<Entities.DtcRecord>> ReadAllDtcsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Clears all DTCs from the connected vehicle.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if DTCs were cleared successfully.</returns>
    Task<bool> ClearDtcsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Reads vehicle identification information.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Vehicle information.</returns>
    Task<Entities.Vehicle> ReadVehicleIdentificationAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Reads live data for the specified PIDs.
    /// </summary>
    /// <param name="pids">Collection of PIDs to read.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Dictionary of PID values.</returns>
    Task<IDictionary<ushort, object>> ReadLiveDataAsync(
        IEnumerable<ushort> pids,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Starts a new diagnostic session.
    /// </summary>
    /// <param name="vehicle">The vehicle being diagnosed.</param>
    /// <param name="technicianName">Optional technician name.</param>
    /// <returns>The created diagnostic session.</returns>
    Task<Entities.DiagnosticSession> StartSessionAsync(Entities.Vehicle vehicle, string? technicianName = null);

    /// <summary>
    /// Ends the current diagnostic session.
    /// </summary>
    /// <param name="session">The session to end.</param>
    /// <param name="notes">Optional session notes.</param>
    Task EndSessionAsync(Entities.DiagnosticSession session, string? notes = null);

    /// <summary>
    /// Event raised when connection state changes.
    /// </summary>
    event EventHandler<Events.ConnectionStateChangedEventArgs>? ConnectionStateChanged;

    /// <summary>
    /// Event raised when a DTC is received.
    /// </summary>
    event EventHandler<Events.DTCReceivedEventArgs>? DtcReceived;

    /// <summary>
    /// Event raised when live data is updated.
    /// </summary>
    event EventHandler<Events.DiagnosticEventArgs>? LiveDataUpdated;
}
