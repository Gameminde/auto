// File: AutoDiagPro.Core/Enums/DiagnosticState.cs

namespace AutoDiagPro.Core.Enums;

/// <summary>
/// State machine states for diagnostic connection.
/// </summary>
public enum DiagnosticState
{
    /// <summary>
    /// Not connected to any vehicle.
    /// </summary>
    Disconnected = 0,

    /// <summary>
    /// Attempting to connect to vehicle.
    /// </summary>
    Connecting = 1,

    /// <summary>
    /// Connected and ready for diagnostics.
    /// </summary>
    Connected = 2,

    /// <summary>
    /// Performing diagnostic operations.
    /// </summary>
    Diagnosing = 3,

    /// <summary>
    /// Performing ECU programming/flashing.
    /// </summary>
    Programming = 4,

    /// <summary>
    /// Disconnecting from vehicle.
    /// </summary>
    Disconnecting = 5,

    /// <summary>
    /// Error state - connection lost or failed.
    /// </summary>
    Error = 6,

    /// <summary>
    /// Device is busy with another operation.
    /// </summary>
    Busy = 7
}

/// <summary>
/// Session types for UDS diagnostic sessions.
/// </summary>
public enum SessionType : byte
{
    /// <summary>
    /// Default session (0x01).
    /// </summary>
    Default = 0x01,

    /// <summary>
    /// Programming session (0x02).
    /// </summary>
    Programming = 0x02,

    /// <summary>
    /// Extended diagnostic session (0x03).
    /// </summary>
    ExtendedDiagnostic = 0x03,

    /// <summary>
    /// Safety system diagnostic session (0x04).
    /// </summary>
    SafetySystem = 0x04
}
