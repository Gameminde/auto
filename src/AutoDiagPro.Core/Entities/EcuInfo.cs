// File: AutoDiagPro.Core/Entities/EcuInfo.cs

namespace AutoDiagPro.Core.Entities;

/// <summary>
/// Represents information about an Electronic Control Unit.
/// </summary>
public class EcuInfo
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
    /// Gets or sets the ECU name/description.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the ECU address (CAN ID or K-Line address).
    /// </summary>
    public uint Address { get; set; }

    /// <summary>
    /// Gets or sets the response address.
    /// </summary>
    public uint? ResponseAddress { get; set; }

    /// <summary>
    /// Gets or sets the ECU part number.
    /// </summary>
    public string? PartNumber { get; set; }

    /// <summary>
    /// Gets or sets the hardware version.
    /// </summary>
    public string? HardwareVersion { get; set; }

    /// <summary>
    /// Gets or sets the software version.
    /// </summary>
    public string? SoftwareVersion { get; set; }

    /// <summary>
    /// Gets or sets the manufacturer.
    /// </summary>
    public string? Manufacturer { get; set; }

    /// <summary>
    /// Gets or sets the manufacturing date.
    /// </summary>
    public string? ManufacturingDate { get; set; }

    /// <summary>
    /// Gets or sets the serial number.
    /// </summary>
    public string? SerialNumber { get; set; }

    /// <summary>
    /// Gets or sets the protocol type used to communicate with this ECU.
    /// </summary>
    public Enums.ProtocolType Protocol { get; set; }

    /// <summary>
    /// Gets or sets the supported security levels.
    /// </summary>
    public string? SupportedSecurityLevels { get; set; }

    /// <summary>
    /// Gets or sets supported UDS services.
    /// </summary>
    public string? SupportedServices { get; set; }

    /// <summary>
    /// Gets or sets additional notes.
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Gets or sets when this ECU was first seen.
    /// </summary>
    public DateTime FirstSeenAt { get; set; }

    /// <summary>
    /// Gets or sets when this ECU was last seen.
    /// </summary>
    public DateTime LastSeenAt { get; set; }

    /// <summary>
    /// Gets the formatted address as a hex string.
    /// </summary>
    public string AddressHex => $"0x{Address:X3}";

    /// <summary>
    /// Gets the display name for this ECU.
    /// </summary>
    public string DisplayName => $"{Name} ({AddressHex})";
}

/// <summary>
/// Represents a live data snapshot.
/// </summary>
public class LiveDataSnapshot
{
    /// <summary>
    /// Gets or sets the unique identifier.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the diagnostic session identifier.
    /// </summary>
    public Guid DiagnosticSessionId { get; set; }

    /// <summary>
    /// Gets or sets the associated diagnostic session.
    /// </summary>
    public DiagnosticSession DiagnosticSession { get; set; } = null!;

    /// <summary>
    /// Gets or sets the timestamp of this snapshot.
    /// </summary>
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// Gets or sets the PID that was read.
    /// </summary>
    public ushort Pid { get; set; }

    /// <summary>
    /// Gets or sets the parameter name.
    /// </summary>
    public string? ParameterName { get; set; }

    /// <summary>
    /// Gets or sets the raw value bytes.
    /// </summary>
    public byte[]? RawValue { get; set; }

    /// <summary>
    /// Gets or sets the decoded value as a string.
    /// </summary>
    public string? DecodedValue { get; set; }

    /// <summary>
    /// Gets or sets the unit of measurement.
    /// </summary>
    public string? Unit { get; set; }

    /// <summary>
    /// Gets or sets the numeric value (if applicable).
    /// </summary>
    public double? NumericValue { get; set; }
}
