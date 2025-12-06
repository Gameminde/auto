// File: AutoDiagPro.Core/Constants/NrcCodes.cs

namespace AutoDiagPro.Core.Constants;

/// <summary>
/// UDS Negative Response Codes (NRC) per ISO 14229-1.
/// </summary>
public static class NrcCodes
{
    /// <summary>General Reject (0x10)</summary>
    public const byte GeneralReject = 0x10;

    /// <summary>Service Not Supported (0x11)</summary>
    public const byte ServiceNotSupported = 0x11;

    /// <summary>Sub-Function Not Supported (0x12)</summary>
    public const byte SubFunctionNotSupported = 0x12;

    /// <summary>Incorrect Message Length Or Invalid Format (0x13)</summary>
    public const byte IncorrectMessageLengthOrInvalidFormat = 0x13;

    /// <summary>Response Too Long (0x14)</summary>
    public const byte ResponseTooLong = 0x14;

    /// <summary>Busy Repeat Request (0x21)</summary>
    public const byte BusyRepeatRequest = 0x21;

    /// <summary>Conditions Not Correct (0x22)</summary>
    public const byte ConditionsNotCorrect = 0x22;

    /// <summary>Request Sequence Error (0x24)</summary>
    public const byte RequestSequenceError = 0x24;

    /// <summary>No Response From Subnet Component (0x25)</summary>
    public const byte NoResponseFromSubnetComponent = 0x25;

    /// <summary>Failure Prevents Execution Of Requested Action (0x26)</summary>
    public const byte FailurePreventsExecutionOfRequestedAction = 0x26;

    /// <summary>Request Out Of Range (0x31)</summary>
    public const byte RequestOutOfRange = 0x31;

    /// <summary>Security Access Denied (0x33)</summary>
    public const byte SecurityAccessDenied = 0x33;

    /// <summary>Invalid Key (0x35)</summary>
    public const byte InvalidKey = 0x35;

    /// <summary>Exceeded Number Of Attempts (0x36)</summary>
    public const byte ExceededNumberOfAttempts = 0x36;

    /// <summary>Required Time Delay Not Expired (0x37)</summary>
    public const byte RequiredTimeDelayNotExpired = 0x37;

    /// <summary>Upload Download Not Accepted (0x70)</summary>
    public const byte UploadDownloadNotAccepted = 0x70;

    /// <summary>Transfer Data Suspended (0x71)</summary>
    public const byte TransferDataSuspended = 0x71;

    /// <summary>General Programming Failure (0x72)</summary>
    public const byte GeneralProgrammingFailure = 0x72;

    /// <summary>Wrong Block Sequence Counter (0x73)</summary>
    public const byte WrongBlockSequenceCounter = 0x73;

    /// <summary>Request Correctly Received - Response Pending (0x78)</summary>
    public const byte RequestCorrectlyReceivedResponsePending = 0x78;

    /// <summary>Alias for RequestCorrectlyReceivedResponsePending (0x78)</summary>
    public const byte ResponsePending = 0x78;

    /// <summary>Sub-Function Not Supported In Active Session (0x7E)</summary>
    public const byte SubFunctionNotSupportedInActiveSession = 0x7E;

    /// <summary>Service Not Supported In Active Session (0x7F)</summary>
    public const byte ServiceNotSupportedInActiveSession = 0x7F;

    // Vehicle condition NRCs (0x81-0x93)

    /// <summary>RPM Too High (0x81)</summary>
    public const byte RpmTooHigh = 0x81;

    /// <summary>RPM Too Low (0x82)</summary>
    public const byte RpmTooLow = 0x82;

    /// <summary>Engine Is Running (0x83)</summary>
    public const byte EngineIsRunning = 0x83;

    /// <summary>Engine Is Not Running (0x84)</summary>
    public const byte EngineIsNotRunning = 0x84;

    /// <summary>Engine Run Time Too Low (0x85)</summary>
    public const byte EngineRunTimeTooLow = 0x85;

    /// <summary>Temperature Too High (0x86)</summary>
    public const byte TemperatureTooHigh = 0x86;

    /// <summary>Temperature Too Low (0x87)</summary>
    public const byte TemperatureTooLow = 0x87;

    /// <summary>Vehicle Speed Too High (0x88)</summary>
    public const byte VehicleSpeedTooHigh = 0x88;

    /// <summary>Vehicle Speed Too Low (0x89)</summary>
    public const byte VehicleSpeedTooLow = 0x89;

    /// <summary>Throttle/Pedal Too High (0x8A)</summary>
    public const byte ThrottlePedalTooHigh = 0x8A;

    /// <summary>Throttle/Pedal Too Low (0x8B)</summary>
    public const byte ThrottlePedalTooLow = 0x8B;

    /// <summary>Transmission Range Not In Neutral (0x8C)</summary>
    public const byte TransmissionRangeNotInNeutral = 0x8C;

    /// <summary>Transmission Range Not In Gear (0x8D)</summary>
    public const byte TransmissionRangeNotInGear = 0x8D;

    /// <summary>Brake Switch Not Closed (0x8F)</summary>
    public const byte BrakeSwitchNotClosed = 0x8F;

    /// <summary>Shifter Lever Not In Park (0x90)</summary>
    public const byte ShifterLeverNotInPark = 0x90;

    /// <summary>Torque Converter Clutch Locked (0x91)</summary>
    public const byte TorqueConverterClutchLocked = 0x91;

    /// <summary>Voltage Too High (0x92)</summary>
    public const byte VoltageTooHigh = 0x92;

    /// <summary>Voltage Too Low (0x93)</summary>
    public const byte VoltageTooLow = 0x93;

    /// <summary>
    /// Gets a human-readable description for an NRC.
    /// </summary>
    /// <param name="nrc">The NRC code.</param>
    /// <returns>Description string.</returns>
    public static string GetDescription(byte nrc)
    {
        return nrc switch
        {
            GeneralReject => "General Reject",
            ServiceNotSupported => "Service Not Supported",
            SubFunctionNotSupported => "Sub-Function Not Supported",
            IncorrectMessageLengthOrInvalidFormat => "Incorrect Message Length Or Invalid Format",
            ResponseTooLong => "Response Too Long",
            BusyRepeatRequest => "Busy - Repeat Request",
            ConditionsNotCorrect => "Conditions Not Correct",
            RequestSequenceError => "Request Sequence Error",
            NoResponseFromSubnetComponent => "No Response From Subnet Component",
            FailurePreventsExecutionOfRequestedAction => "Failure Prevents Execution Of Requested Action",
            RequestOutOfRange => "Request Out Of Range",
            SecurityAccessDenied => "Security Access Denied",
            InvalidKey => "Invalid Key",
            ExceededNumberOfAttempts => "Exceeded Number Of Attempts",
            RequiredTimeDelayNotExpired => "Required Time Delay Not Expired",
            UploadDownloadNotAccepted => "Upload/Download Not Accepted",
            TransferDataSuspended => "Transfer Data Suspended",
            GeneralProgrammingFailure => "General Programming Failure",
            WrongBlockSequenceCounter => "Wrong Block Sequence Counter",
            RequestCorrectlyReceivedResponsePending => "Request Correctly Received - Response Pending",
            SubFunctionNotSupportedInActiveSession => "Sub-Function Not Supported In Active Session",
            ServiceNotSupportedInActiveSession => "Service Not Supported In Active Session",
            RpmTooHigh => "RPM Too High",
            RpmTooLow => "RPM Too Low",
            EngineIsRunning => "Engine Is Running",
            EngineIsNotRunning => "Engine Is Not Running",
            VoltageTooHigh => "Voltage Too High",
            VoltageTooLow => "Voltage Too Low",
            _ => $"Unknown NRC (0x{nrc:X2})"
        };
    }

    /// <summary>
    /// Checks if the NRC indicates we should retry the request.
    /// </summary>
    /// <param name="nrc">The NRC code.</param>
    /// <returns>True if should retry.</returns>
    public static bool ShouldRetry(byte nrc)
    {
        return nrc is BusyRepeatRequest or RequestCorrectlyReceivedResponsePending;
    }
}
