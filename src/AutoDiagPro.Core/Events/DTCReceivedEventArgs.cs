// File: AutoDiagPro.Core/Events/DTCReceivedEventArgs.cs

namespace AutoDiagPro.Core.Events;

/// <summary>
/// Event arguments for when a DTC is received during diagnosis.
/// </summary>
public class DTCReceivedEventArgs : EventArgs
{
    /// <summary>
    /// Gets the timestamp when the DTC was received.
    /// </summary>
    public DateTime Timestamp { get; }

    /// <summary>
    /// Gets the DTC code (e.g., "P0300").
    /// </summary>
    public string DtcCode { get; }

    /// <summary>
    /// Gets the description of the DTC.
    /// </summary>
    public string? Description { get; }

    /// <summary>
    /// Gets the ECU address that reported this DTC.
    /// </summary>
    public uint? EcuAddress { get; }

    /// <summary>
    /// Gets the ECU name that reported this DTC.
    /// </summary>
    public string? EcuName { get; }

    /// <summary>
    /// Gets the status byte of the DTC.
    /// </summary>
    public byte StatusByte { get; }

    /// <summary>
    /// Gets the DTC status flags.
    /// </summary>
    public Enums.DtcStatusMask Status { get; }

    /// <summary>
    /// Gets a value indicating whether the DTC is currently active.
    /// </summary>
    public bool IsActive => (Status & Enums.DtcStatusMask.TestFailed) != 0;

    /// <summary>
    /// Gets a value indicating whether the DTC is pending.
    /// </summary>
    public bool IsPending => (Status & Enums.DtcStatusMask.PendingDtc) != 0;

    /// <summary>
    /// Gets a value indicating whether the DTC is confirmed.
    /// </summary>
    public bool IsConfirmed => (Status & Enums.DtcStatusMask.ConfirmedDtc) != 0;

    /// <summary>
    /// Gets the raw DTC bytes.
    /// </summary>
    public byte[] RawBytes { get; }

    /// <summary>
    /// Gets the DTC record entity (if created).
    /// </summary>
    public Entities.DtcRecord? Dtc { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="DTCReceivedEventArgs"/> class.
    /// </summary>
    /// <param name="dtcCode">The DTC code.</param>
    /// <param name="statusByte">The status byte.</param>
    /// <param name="rawBytes">The raw bytes.</param>
    /// <param name="description">Optional description.</param>
    /// <param name="ecuAddress">Optional ECU address.</param>
    /// <param name="ecuName">Optional ECU name.</param>
    public DTCReceivedEventArgs(
        string dtcCode,
        byte statusByte,
        byte[] rawBytes,
        string? description = null,
        uint? ecuAddress = null,
        string? ecuName = null)
    {
        Timestamp = DateTime.UtcNow;
        DtcCode = dtcCode;
        StatusByte = statusByte;
        Status = (Enums.DtcStatusMask)statusByte;
        RawBytes = rawBytes;
        Description = description;
        EcuAddress = ecuAddress;
        EcuName = ecuName;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DTCReceivedEventArgs"/> class from a DTC record.
    /// </summary>
    /// <param name="dtcRecord">The DTC record entity.</param>
    public DTCReceivedEventArgs(Entities.DtcRecord dtcRecord)
    {
        Timestamp = DateTime.UtcNow;
        Dtc = dtcRecord;
        DtcCode = dtcRecord.DtcCode;
        Description = dtcRecord.Description;
        StatusByte = dtcRecord.StatusByte ?? 0;
        Status = (Enums.DtcStatusMask)StatusByte;
        RawBytes = Array.Empty<byte>();
    }

    /// <summary>
    /// Gets a severity level for the DTC based on its status and type.
    /// </summary>
    /// <returns>Severity level (1=Low, 2=Medium, 3=High).</returns>
    public int GetSeverity()
    {
        // Active and confirmed = High
        if (IsActive && IsConfirmed)
        {
            return 3;
        }

        // Confirmed but not active = Medium
        if (IsConfirmed)
        {
            return 2;
        }

        // Pending = Low
        return 1;
    }
}
