// File: AutoDiagPro.Core/Events/ConnectionStateChangedEventArgs.cs

namespace AutoDiagPro.Core.Events;

/// <summary>
/// Event arguments for connection state changes.
/// </summary>
public class ConnectionStateChangedEventArgs : EventArgs
{
    /// <summary>
    /// Gets the timestamp of the state change.
    /// </summary>
    public DateTime Timestamp { get; }

    /// <summary>
    /// Gets the previous state.
    /// </summary>
    public Enums.DiagnosticState PreviousState { get; }

    /// <summary>
    /// Gets the new state.
    /// </summary>
    public Enums.DiagnosticState NewState { get; }

    /// <summary>
    /// Gets a value indicating whether currently connected.
    /// </summary>
    public bool IsConnected => NewState == Enums.DiagnosticState.Connected ||
                               NewState == Enums.DiagnosticState.Diagnosing ||
                               NewState == Enums.DiagnosticState.Programming;

    /// <summary>
    /// Gets the protocol in use (if connected).
    /// </summary>
    public Enums.ProtocolType? Protocol { get; }

    /// <summary>
    /// Gets the device name (if connected).
    /// </summary>
    public string? DeviceName { get; }

    /// <summary>
    /// Gets the error message (if error state).
    /// </summary>
    public string? ErrorMessage { get; private init; }

    /// <summary>
    /// Gets the exception that caused an error state.
    /// </summary>
    public Exception? Exception { get; private init; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ConnectionStateChangedEventArgs"/> class.
    /// </summary>
    /// <param name="previousState">The previous state.</param>
    /// <param name="newState">The new state.</param>
    /// <param name="protocol">The protocol (if connected).</param>
    /// <param name="deviceName">The device name (if connected).</param>
    public ConnectionStateChangedEventArgs(
        Enums.DiagnosticState previousState,
        Enums.DiagnosticState newState,
        Enums.ProtocolType? protocol = null,
        string? deviceName = null)
    {
        Timestamp = DateTime.UtcNow;
        PreviousState = previousState;
        NewState = newState;
        Protocol = protocol;
        DeviceName = deviceName;
    }

    /// <summary>
    /// Creates a ConnectionStateChangedEventArgs for an error state.
    /// </summary>
    /// <param name="previousState">The previous state.</param>
    /// <param name="errorMessage">The error message.</param>
    /// <param name="exception">The exception that caused the error.</param>
    /// <returns>A new ConnectionStateChangedEventArgs.</returns>
    public static ConnectionStateChangedEventArgs Error(
        Enums.DiagnosticState previousState,
        string errorMessage,
        Exception? exception = null)
    {
        return new ConnectionStateChangedEventArgs(previousState, Enums.DiagnosticState.Error)
        {
            ErrorMessage = errorMessage,
            Exception = exception
        };
    }
}
