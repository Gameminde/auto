// File: AutoDiagPro.Core/Entities/DtcRecord.cs

namespace AutoDiagPro.Core.Entities;

/// <summary>
/// Represents a Diagnostic Trouble Code record.
/// </summary>
public class DtcRecord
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
    /// Gets or sets the DTC code (e.g., "P0300").
    /// </summary>
    public string DtcCode { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the description of the DTC.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the ECU address that reported this DTC.
    /// </summary>
    public string? EcuAddress { get; set; }

    /// <summary>
    /// Gets or sets the ECU name.
    /// </summary>
    public string? EcuName { get; set; }

    /// <summary>
    /// Gets or sets the DTC status.
    /// </summary>
    public DtcStatus Status { get; set; }

    /// <summary>
    /// Gets or sets the raw status byte.
    /// </summary>
    public byte? StatusByte { get; set; }

    /// <summary>
    /// Gets or sets the freeze frame data index.
    /// </summary>
    public int? FreezeFrameIndex { get; set; }

    /// <summary>
    /// Gets or sets when this DTC was recorded.
    /// </summary>
    public DateTime RecordedAt { get; set; }

    /// <summary>
    /// Gets or sets whether this DTC was cleared.
    /// </summary>
    public bool WasCleared { get; set; }

    /// <summary>
    /// Gets or sets when the DTC was cleared.
    /// </summary>
    public DateTime? ClearedAt { get; set; }

    /// <summary>
    /// Gets or sets the raw DTC bytes.
    /// </summary>
    public byte[]? RawBytes { get; set; }

    /// <summary>
    /// Gets the DTC type from the first character (P, C, B, U).
    /// </summary>
    public DtcType Type => DtcCode.Length > 0 ? DtcCode[0] switch
    {
        'P' => DtcType.Powertrain,
        'C' => DtcType.Chassis,
        'B' => DtcType.Body,
        'U' => DtcType.Network,
        _ => DtcType.Unknown
    } : DtcType.Unknown;

    /// <summary>
    /// Gets a value indicating if this is a generic OBD-II code (P0xxx).
    /// </summary>
    public bool IsGenericObd2 => DtcCode.Length >= 2 &&
                                  DtcCode[0] == 'P' &&
                                  DtcCode[1] == '0';

    /// <summary>
    /// Creates a DTC code string from raw bytes.
    /// </summary>
    /// <param name="byte1">First byte.</param>
    /// <param name="byte2">Second byte.</param>
    /// <returns>DTC code string.</returns>
    public static string FromBytes(byte byte1, byte byte2)
    {
        var firstChar = ((byte1 >> 6) & 0x03) switch
        {
            0 => 'P',
            1 => 'C',
            2 => 'B',
            3 => 'U',
            _ => 'P'
        };

        var secondChar = ((byte1 >> 4) & 0x03).ToString();
        var thirdChar = (byte1 & 0x0F).ToString("X");
        var fourthChar = ((byte2 >> 4) & 0x0F).ToString("X");
        var fifthChar = (byte2 & 0x0F).ToString("X");

        return $"{firstChar}{secondChar}{thirdChar}{fourthChar}{fifthChar}";
    }

    /// <summary>
    /// Parses a DTC code to raw bytes.
    /// </summary>
    /// <param name="dtcCode">The DTC code.</param>
    /// <returns>Two-byte array, or [0,0] if parsing fails.</returns>
    public static byte[] ToBytes(string dtcCode)
    {
        if (string.IsNullOrWhiteSpace(dtcCode) || dtcCode.Length != 5)
        {
            return new byte[] { 0, 0 };
        }

        try
        {
            var typeNibble = dtcCode[0] switch
            {
                'P' or 'p' => 0,
                'C' or 'c' => 1,
                'B' or 'b' => 2,
                'U' or 'u' => 3,
                _ => -1
            };

            if (typeNibble < 0)
            {
                return new byte[] { 0, 0 };
            }

            // Second character must be 0-3
            if (!int.TryParse(dtcCode[1].ToString(), out var secondDigit) || secondDigit > 3)
            {
                return new byte[] { 0, 0 };
            }

            // Characters 3-5 must be hex
            if (!int.TryParse(dtcCode[2].ToString(), System.Globalization.NumberStyles.HexNumber, null, out var byte1Low) ||
                !int.TryParse(dtcCode[3].ToString(), System.Globalization.NumberStyles.HexNumber, null, out var byte2High) ||
                !int.TryParse(dtcCode[4].ToString(), System.Globalization.NumberStyles.HexNumber, null, out var byte2Low))
            {
                return new byte[] { 0, 0 };
            }

            var byte1High = (typeNibble << 2) | (secondDigit & 0x03);

            return new byte[]
            {
                (byte)((byte1High << 4) | byte1Low),
                (byte)((byte2High << 4) | byte2Low)
            };
        }
        catch
        {
            return new byte[] { 0, 0 };
        }
    }
}

/// <summary>
/// DTC status.
/// </summary>
public enum DtcStatus
{
    /// <summary>Unknown status.</summary>
    Unknown = 0,

    /// <summary>Pending DTC.</summary>
    Pending = 1,

    /// <summary>Confirmed DTC.</summary>
    Confirmed = 2,

    /// <summary>Permanent DTC.</summary>
    Permanent = 3,

    /// <summary>Historical DTC.</summary>
    Historical = 4
}

/// <summary>
/// DTC type based on first character.
/// </summary>
public enum DtcType
{
    /// <summary>Unknown type.</summary>
    Unknown = 0,

    /// <summary>Powertrain (P codes).</summary>
    Powertrain = 1,

    /// <summary>Chassis (C codes).</summary>
    Chassis = 2,

    /// <summary>Body (B codes).</summary>
    Body = 3,

    /// <summary>Network/Communication (U codes).</summary>
    Network = 4
}
