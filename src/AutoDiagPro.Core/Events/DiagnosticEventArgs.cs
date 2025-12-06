// File: AutoDiagPro.Core/Events/DiagnosticEventArgs.cs

namespace AutoDiagPro.Core.Events;

/// <summary>
/// Event arguments for diagnostic events.
/// </summary>
public class DiagnosticEventArgs : EventArgs
{
    /// <summary>
    /// Gets the timestamp of the event.
    /// </summary>
    public DateTime Timestamp { get; }

    /// <summary>
    /// Gets the service ID related to this event.
    /// </summary>
    public byte? ServiceId { get; }

    /// <summary>
    /// Gets the raw data associated with this event.
    /// </summary>
    public byte[]? Data { get; }

    /// <summary>
    /// Gets the request data.
    /// </summary>
    public byte[]? Request { get; }

    /// <summary>
    /// Gets the response data.
    /// </summary>
    public byte[]? Response { get; }

    /// <summary>
    /// Gets the message or description.
    /// </summary>
    public string? Message { get; }

    /// <summary>
    /// Gets whether this was a successful operation.
    /// </summary>
    public bool IsSuccess { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="DiagnosticEventArgs"/> class.
    /// </summary>
    /// <param name="isSuccess">Whether the operation succeeded.</param>
    /// <param name="message">Optional message.</param>
    /// <param name="serviceId">Optional service ID.</param>
    /// <param name="data">Optional data.</param>
    public DiagnosticEventArgs(
        bool isSuccess = true,
        string? message = null,
        byte? serviceId = null,
        byte[]? data = null)
    {
        Timestamp = DateTime.UtcNow;
        IsSuccess = isSuccess;
        Message = message;
        ServiceId = serviceId;
        Data = data;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DiagnosticEventArgs"/> class for request/response scenarios.
    /// </summary>
    /// <param name="request">The request bytes.</param>
    /// <param name="response">The response bytes.</param>
    /// <param name="isSuccess">Whether the operation succeeded.</param>
    /// <param name="message">Optional message.</param>
    public DiagnosticEventArgs(
        byte[] request,
        byte[] response,
        bool isSuccess,
        string? message = null)
    {
        Timestamp = DateTime.UtcNow;
        Request = request;
        Response = response;
        Data = response;
        IsSuccess = isSuccess;
        Message = message;
        ServiceId = request?.Length > 0 ? request[0] : null;
    }
}


/// <summary>
/// Event arguments for live data updates.
/// </summary>
public class LiveDataEventArgs : DiagnosticEventArgs
{
    /// <summary>
    /// Gets the PID that was read.
    /// </summary>
    public ushort Pid { get; }

    /// <summary>
    /// Gets the decoded value.
    /// </summary>
    public object? Value { get; }

    /// <summary>
    /// Gets the unit of measurement.
    /// </summary>
    public string? Unit { get; }

    /// <summary>
    /// Gets the parameter name.
    /// </summary>
    public string? ParameterName { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="LiveDataEventArgs"/> class.
    /// </summary>
    /// <param name="pid">The PID.</param>
    /// <param name="value">The decoded value.</param>
    /// <param name="unit">The unit.</param>
    /// <param name="parameterName">The parameter name.</param>
    /// <param name="rawData">The raw data bytes.</param>
    public LiveDataEventArgs(
        ushort pid,
        object? value,
        string? unit = null,
        string? parameterName = null,
        byte[]? rawData = null)
        : base(true, null, null, rawData)
    {
        Pid = pid;
        Value = value;
        Unit = unit;
        ParameterName = parameterName;
    }
}
