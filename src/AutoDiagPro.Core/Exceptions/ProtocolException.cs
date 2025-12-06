// File: AutoDiagPro.Core/Exceptions/ProtocolException.cs

namespace AutoDiagPro.Core.Exceptions;

/// <summary>
/// Exception thrown when a diagnostic protocol error occurs.
/// </summary>
public class ProtocolException : Exception
{
    /// <summary>
    /// Gets the service ID that caused the error.
    /// </summary>
    public byte? ServiceId { get; }

    /// <summary>
    /// Gets the Negative Response Code (NRC).
    /// </summary>
    public byte? NegativeResponseCode { get; }

    /// <summary>
    /// Gets the description of the NRC.
    /// </summary>
    public string? NrcDescription { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ProtocolException"/> class.
    /// </summary>
    public ProtocolException()
        : base("A protocol error occurred.")
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ProtocolException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    public ProtocolException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ProtocolException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The inner exception.</param>
    public ProtocolException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ProtocolException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="serviceId">The service ID.</param>
    /// <param name="nrc">The negative response code.</param>
    /// <param name="nrcDescription">Description of the NRC.</param>
    public ProtocolException(string message, byte serviceId, byte nrc, string? nrcDescription = null)
        : base(message)
    {
        ServiceId = serviceId;
        NegativeResponseCode = nrc;
        NrcDescription = nrcDescription;
    }

    /// <summary>
    /// Creates a ProtocolException from a negative response.
    /// </summary>
    /// <param name="negativeResponse">The negative response bytes (7F SID NRC).</param>
    /// <returns>A new ProtocolException.</returns>
    public static ProtocolException FromNegativeResponse(byte[] negativeResponse)
    {
        if (negativeResponse.Length < 3 || negativeResponse[0] != 0x7F)
        {
            return new ProtocolException("Invalid negative response format");
        }

        var serviceId = negativeResponse[1];
        var nrc = negativeResponse[2];
        var description = GetNrcDescription(nrc);

        return new ProtocolException(
            $"Negative response for service 0x{serviceId:X2}: {description} (NRC: 0x{nrc:X2})",
            serviceId,
            nrc,
            description);
    }

    private static string GetNrcDescription(byte nrc)
    {
        return nrc switch
        {
            0x10 => "General Reject",
            0x11 => "Service Not Supported",
            0x12 => "Sub-Function Not Supported",
            0x13 => "Incorrect Message Length Or Invalid Format",
            0x14 => "Response Too Long",
            0x21 => "Busy Repeat Request",
            0x22 => "Conditions Not Correct",
            0x24 => "Request Sequence Error",
            0x25 => "No Response From Subnet Component",
            0x26 => "Failure Prevents Execution Of Requested Action",
            0x31 => "Request Out Of Range",
            0x33 => "Security Access Denied",
            0x35 => "Invalid Key",
            0x36 => "Exceeded Number Of Attempts",
            0x37 => "Required Time Delay Not Expired",
            0x70 => "Upload Download Not Accepted",
            0x71 => "Transfer Data Suspended",
            0x72 => "General Programming Failure",
            0x73 => "Wrong Block Sequence Counter",
            0x78 => "Request Correctly Received - Response Pending",
            0x7E => "Sub-Function Not Supported In Active Session",
            0x7F => "Service Not Supported In Active Session",
            _ => $"Unknown NRC (0x{nrc:X2})"
        };
    }
}
