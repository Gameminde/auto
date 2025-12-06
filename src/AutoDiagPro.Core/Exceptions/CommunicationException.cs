// File: AutoDiagPro.Core/Exceptions/CommunicationException.cs

namespace AutoDiagPro.Core.Exceptions;

/// <summary>
/// Exception thrown when a communication error occurs with the VCI or vehicle.
/// </summary>
public class CommunicationException : Exception
{
    /// <summary>
    /// Gets the error code if available.
    /// </summary>
    public int? ErrorCode { get; }

    /// <summary>
    /// Gets additional context about the error.
    /// </summary>
    public string? Context { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="CommunicationException"/> class.
    /// </summary>
    public CommunicationException()
        : base("A communication error occurred.")
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="CommunicationException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    public CommunicationException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="CommunicationException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The inner exception.</param>
    public CommunicationException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="CommunicationException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="context">Additional context (operation name).</param>
    public CommunicationException(string message, string context)
        : base($"{message} ({context})")
    {
        Context = context;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="CommunicationException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="errorCode">The error code.</param>
    /// <param name="context">Additional context.</param>
    public CommunicationException(string message, int errorCode, string? context = null)
        : base(message)
    {
        ErrorCode = errorCode;
        Context = context;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="CommunicationException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="context">Additional context (operation name).</param>
    /// <param name="timeoutMs">Timeout value if applicable.</param>
    public CommunicationException(string message, string context, int timeoutMs)
        : base($"{message} ({context}, timeout: {timeoutMs}ms)")
    {
        Context = context;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="CommunicationException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="context">Additional context (operation name).</param>
    /// <param name="innerException">The inner exception.</param>
    public CommunicationException(string message, string context, Exception innerException)
        : base($"{message} ({context})", innerException)
    {
        Context = context;
    }
}
