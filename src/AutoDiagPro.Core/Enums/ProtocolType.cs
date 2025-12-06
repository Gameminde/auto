// File: AutoDiagPro.Core/Enums/ProtocolType.cs

namespace AutoDiagPro.Core.Enums;

/// <summary>
/// Enumeration of supported diagnostic protocols.
/// </summary>
public enum ProtocolType
{
    /// <summary>
    /// Unknown or unspecified protocol.
    /// </summary>
    Unknown = 0,

    /// <summary>
    /// J1850 Variable Pulse Width (GM, Chrysler pre-2008).
    /// </summary>
    J1850VPW = 1,

    /// <summary>
    /// J1850 Pulse Width Modulation (Ford pre-2008).
    /// </summary>
    J1850PWM = 2,

    /// <summary>
    /// ISO 9141-2 (European, Asian vehicles).
    /// </summary>
    ISO9141 = 3,

    /// <summary>
    /// ISO 14230 KWP2000 (Keyword Protocol 2000).
    /// </summary>
    KWP2000 = 4,

    /// <summary>
    /// Raw CAN bus communication.
    /// </summary>
    CAN = 5,

    /// <summary>
    /// ISO 15765 CAN with ISO-TP transport (UDS/OBD-II over CAN).
    /// </summary>
    ISO15765 = 6,

    /// <summary>
    /// OBD-II generic protocol (auto-detect).
    /// </summary>
    OBD2 = 7,

    /// <summary>
    /// UDS (Unified Diagnostic Services) ISO 14229.
    /// </summary>
    UDS = 8,

    /// <summary>
    /// DoIP (Diagnostic over IP) - Ethernet based.
    /// </summary>
    DoIP = 9,

    /// <summary>
    /// CAN FD (CAN with Flexible Data Rate).
    /// </summary>
    CAN_FD = 10
}
