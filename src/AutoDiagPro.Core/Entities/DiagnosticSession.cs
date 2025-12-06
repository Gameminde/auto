// File: AutoDiagPro.Core/Entities/DiagnosticSession.cs

namespace AutoDiagPro.Core.Entities;

/// <summary>
/// Represents a diagnostic session on a vehicle.
/// </summary>
public class DiagnosticSession
{
    /// <summary>
    /// Gets or sets the unique identifier.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the vehicle identifier.
    /// </summary>
    public Guid VehicleId { get; set; }

    /// <summary>
    /// Gets or sets the associated vehicle.
    /// </summary>
    public Vehicle Vehicle { get; set; } = null!;

    /// <summary>
    /// Gets or sets the session start time.
    /// </summary>
    public DateTime StartTime { get; set; }

    /// <summary>
    /// Gets or sets the session end time.
    /// </summary>
    public DateTime? EndTime { get; set; }

    /// <summary>
    /// Gets or sets the protocol used during this session.
    /// </summary>
    public string? ProtocolUsed { get; set; }

    /// <summary>
    /// Gets or sets the VCI device name used.
    /// </summary>
    public string? VciDevice { get; set; }

    /// <summary>
    /// Gets or sets the technician name.
    /// </summary>
    public string? TechnicianName { get; set; }

    /// <summary>
    /// Gets or sets session notes.
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Gets or sets the session status.
    /// </summary>
    public SessionStatus Status { get; set; }

    /// <summary>
    /// Gets or sets the mileage at the time of this session.
    /// </summary>
    public int? MileageAtSession { get; set; }

    /// <summary>
    /// Gets or sets the collection of DTCs recorded during this session.
    /// </summary>
    public ICollection<DtcRecord> DtcRecords { get; set; } = new List<DtcRecord>();

    /// <summary>
    /// Gets or sets the collection of live data snapshots.
    /// </summary>
    public ICollection<LiveDataSnapshot> LiveDataSnapshots { get; set; } = new List<LiveDataSnapshot>();

    /// <summary>
    /// Gets the duration of the session.
    /// </summary>
    public TimeSpan? Duration => EndTime.HasValue
        ? EndTime.Value - StartTime
        : DateTime.UtcNow - StartTime;

    /// <summary>
    /// Gets a value indicating whether the session is still in progress.
    /// </summary>
    public bool IsInProgress => Status == SessionStatus.InProgress;

    /// <summary>
    /// Gets the count of DTCs found in this session.
    /// </summary>
    public int DtcCount => DtcRecords.Count;

    /// <summary>
    /// Ends the session.
    /// </summary>
    /// <param name="notes">Optional notes.</param>
    /// <param name="status">The final status.</param>
    public void End(string? notes = null, SessionStatus status = SessionStatus.Completed)
    {
        EndTime = DateTime.UtcNow;
        Status = status;

        if (!string.IsNullOrWhiteSpace(notes))
        {
            Notes = string.IsNullOrWhiteSpace(Notes)
                ? notes
                : $"{Notes}{Environment.NewLine}{notes}";
        }
    }
}

/// <summary>
/// Status of a diagnostic session.
/// </summary>
public enum SessionStatus
{
    /// <summary>Session is in progress.</summary>
    InProgress = 0,

    /// <summary>Session completed successfully.</summary>
    Completed = 1,

    /// <summary>Session was cancelled.</summary>
    Cancelled = 2,

    /// <summary>Session ended with an error.</summary>
    Error = 3
}
