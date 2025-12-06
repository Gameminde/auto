// File: AutoDiagPro.Core/Enums/SecurityLevel.cs

namespace AutoDiagPro.Core.Enums;

/// <summary>
/// UDS Security Access levels (ISO 14229-1).
/// Odd numbers are seed requests, even numbers are key sends.
/// </summary>
public enum SecurityLevel : byte
{
    /// <summary>
    /// No security access required.
    /// </summary>
    None = 0x00,

    /// <summary>
    /// Security level 1 - Request seed.
    /// </summary>
    Level1_RequestSeed = 0x01,

    /// <summary>
    /// Security level 1 - Send key.
    /// </summary>
    Level1_SendKey = 0x02,

    /// <summary>
    /// Security level 3 - Request seed (extended).
    /// </summary>
    Level3_RequestSeed = 0x03,

    /// <summary>
    /// Security level 3 - Send key (extended).
    /// </summary>
    Level3_SendKey = 0x04,

    /// <summary>
    /// Security level 5 - Request seed.
    /// </summary>
    Level5_RequestSeed = 0x05,

    /// <summary>
    /// Security level 5 - Send key.
    /// </summary>
    Level5_SendKey = 0x06,

    /// <summary>
    /// Security level 17 (0x11) - Request seed (programming).
    /// </summary>
    Level17_RequestSeed = 0x11,

    /// <summary>
    /// Security level 17 (0x12) - Send key (programming).
    /// </summary>
    Level17_SendKey = 0x12,

    /// <summary>
    /// Security level 19 (0x13) - Request seed (extended programming).
    /// </summary>
    Level19_RequestSeed = 0x13,

    /// <summary>
    /// Security level 19 (0x14) - Send key (extended programming).
    /// </summary>
    Level19_SendKey = 0x14
}

/// <summary>
/// DTC status flags per ISO 14229-1.
/// </summary>
[Flags]
public enum DtcStatusMask : byte
{
    /// <summary>
    /// Test failed (DTC currently active).
    /// </summary>
    TestFailed = 0x01,

    /// <summary>
    /// Test failed this operation cycle.
    /// </summary>
    TestFailedThisOperationCycle = 0x02,

    /// <summary>
    /// Pending DTC (malfunction detected but not confirmed).
    /// </summary>
    PendingDtc = 0x04,

    /// <summary>
    /// Confirmed DTC (malfunction confirmed).
    /// </summary>
    ConfirmedDtc = 0x08,

    /// <summary>
    /// Test not completed since last clear.
    /// </summary>
    TestNotCompletedSinceLastClear = 0x10,

    /// <summary>
    /// Test failed since last clear.
    /// </summary>
    TestFailedSinceLastClear = 0x20,

    /// <summary>
    /// Test not completed this operation cycle.
    /// </summary>
    TestNotCompletedThisOperationCycle = 0x40,

    /// <summary>
    /// Warning indicator requested.
    /// </summary>
    WarningIndicatorRequested = 0x80,

    /// <summary>
    /// All status bits set - used for reading all DTCs.
    /// </summary>
    All = 0xFF
}
