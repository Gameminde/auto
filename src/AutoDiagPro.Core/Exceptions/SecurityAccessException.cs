// File: AutoDiagPro.Core/Exceptions/SecurityAccessException.cs

namespace AutoDiagPro.Core.Exceptions;

/// <summary>
/// Exception thrown when security access fails.
/// </summary>
public class SecurityAccessException : Exception
{
    /// <summary>
    /// Gets the security level that was being attempted.
    /// </summary>
    public byte? SecurityLevel { get; }

    /// <summary>
    /// Gets the Negative Response Code if available.
    /// </summary>
    public byte? NegativeResponseCode { get; }

    /// <summary>
    /// Gets the number of remaining attempts before lockout.
    /// </summary>
    public int? RemainingAttempts { get; }

    /// <summary>
    /// Gets the required delay before next attempt (in seconds).
    /// </summary>
    public int? RequiredDelaySeconds { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="SecurityAccessException"/> class.
    /// </summary>
    public SecurityAccessException()
        : base("Security access denied.")
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SecurityAccessException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    public SecurityAccessException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SecurityAccessException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The inner exception.</param>
    public SecurityAccessException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SecurityAccessException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="securityLevel">The security level attempted.</param>
    /// <param name="nrc">The negative response code.</param>
    public SecurityAccessException(string message, byte securityLevel, byte? nrc = null)
        : base(message)
    {
        SecurityLevel = securityLevel;
        NegativeResponseCode = nrc;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SecurityAccessException"/> class for lockout scenarios.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="securityLevel">The security level attempted.</param>
    /// <param name="remainingAttempts">Remaining attempts before lockout.</param>
    /// <param name="requiredDelaySeconds">Required delay before retry.</param>
    public SecurityAccessException(
        string message,
        byte securityLevel,
        int remainingAttempts,
        int requiredDelaySeconds)
        : base(message)
    {
        SecurityLevel = securityLevel;
        RemainingAttempts = remainingAttempts;
        RequiredDelaySeconds = requiredDelaySeconds;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SecurityAccessException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="securityLevel">The security level attempted.</param>
    /// <param name="nrc">The negative response code.</param>
    /// <param name="innerException">The inner exception.</param>
    public SecurityAccessException(
        string message,
        byte securityLevel,
        byte nrc,
        Exception innerException)
        : base(message, innerException)
    {
        SecurityLevel = securityLevel;
        NegativeResponseCode = nrc;
    }
}
