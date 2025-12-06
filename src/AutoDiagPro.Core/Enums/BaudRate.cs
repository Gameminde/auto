// File: AutoDiagPro.Core/Enums/BaudRate.cs

namespace AutoDiagPro.Core.Enums;

/// <summary>
/// Common baud rates for automotive communication protocols.
/// </summary>
public enum BaudRate : uint
{
    /// <summary>
    /// Auto-detect baud rate.
    /// </summary>
    Auto = 0,

    /// <summary>
    /// 9600 baud - ISO 9141-2, KWP2000 slow init.
    /// </summary>
    Baud9600 = 9600,

    /// <summary>
    /// 10400 baud - ISO 9141-2, KWP2000.
    /// </summary>
    Baud10400 = 10400,

    /// <summary>
    /// 41600 baud - J1850 VPW.
    /// </summary>
    Baud41600 = 41600,

    /// <summary>
    /// 125000 baud - Low speed CAN.
    /// </summary>
    CAN125K = 125000,

    /// <summary>
    /// 250000 baud - Medium speed CAN (trucks, heavy vehicles).
    /// </summary>
    CAN250K = 250000,

    /// <summary>
    /// 500000 baud - High speed CAN (most common for diagnostics).
    /// </summary>
    CAN500K = 500000,

    /// <summary>
    /// 1000000 baud - CAN FD arbitration phase.
    /// </summary>
    CAN1M = 1000000,

    /// <summary>
    /// 2000000 baud - CAN FD data phase.
    /// </summary>
    CANFD2M = 2000000,

    /// <summary>
    /// 5000000 baud - CAN FD data phase high speed.
    /// </summary>
    CANFD5M = 5000000
}
