// File: AutoDiagPro.Core/Exceptions/VciException.cs

namespace AutoDiagPro.Core.Exceptions;

/// <summary>
/// Exception thrown when a VCI device error occurs.
/// </summary>
public class VciException : Exception
{
    /// <summary>
    /// Gets the J2534 error code if applicable.
    /// </summary>
    public int? J2534ErrorCode { get; }

    /// <summary>
    /// Gets the device identifier.
    /// </summary>
    public string? DeviceId { get; }

    /// <summary>
    /// Gets the API function that failed.
    /// </summary>
    public string? FailedFunction { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="VciException"/> class.
    /// </summary>
    public VciException()
        : base("A VCI device error occurred.")
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="VciException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    public VciException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="VciException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The inner exception.</param>
    public VciException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="VciException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="j2534ErrorCode">The J2534 error code.</param>
    /// <param name="failedFunction">The API function that failed.</param>
    /// <param name="deviceId">The device identifier.</param>
    public VciException(string message, int j2534ErrorCode, string? failedFunction = null, string? deviceId = null)
        : base(message)
    {
        J2534ErrorCode = j2534ErrorCode;
        FailedFunction = failedFunction;
        DeviceId = deviceId;
    }

    /// <summary>
    /// Creates a VciException from a J2534 error code.
    /// </summary>
    /// <param name="errorCode">The J2534 error code.</param>
    /// <param name="functionName">The function that returned the error.</param>
    /// <returns>A new VciException.</returns>
    public static VciException FromJ2534Error(int errorCode, string functionName)
    {
        var description = GetJ2534ErrorDescription(errorCode);
        return new VciException(
            $"J2534 {functionName} failed: {description} (Error: 0x{errorCode:X2})",
            errorCode,
            functionName);
    }

    private static string GetJ2534ErrorDescription(int errorCode)
    {
        return errorCode switch
        {
            0x00 => "No Error",
            0x01 => "Not Supported",
            0x02 => "Invalid Channel ID",
            0x03 => "Invalid Protocol ID",
            0x04 => "Null Parameter",
            0x05 => "Invalid IOCTL Value",
            0x06 => "Invalid Flags",
            0x07 => "Failed",
            0x08 => "Device Not Connected",
            0x09 => "Timeout",
            0x0A => "Invalid Message",
            0x0B => "Invalid Time Interval",
            0x0C => "Exceeded Limit",
            0x0D => "Invalid Message ID",
            0x0E => "Device In Use",
            0x0F => "Invalid IOCTL ID",
            0x10 => "Buffer Empty",
            0x11 => "Buffer Full",
            0x12 => "Buffer Overflow",
            0x13 => "Pin Invalid",
            0x14 => "Channel In Use",
            0x15 => "Message Protocol ID",
            0x16 => "Invalid Filter ID",
            0x17 => "No Flow Control",
            0x18 => "Not Unique",
            0x19 => "Invalid Baud Rate",
            0x1A => "Invalid Device ID",
            _ => $"Unknown Error (0x{errorCode:X2})"
        };
    }
}
