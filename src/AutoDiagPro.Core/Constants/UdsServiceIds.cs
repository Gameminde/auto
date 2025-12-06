// File: AutoDiagPro.Core/Constants/UdsServiceIds.cs

namespace AutoDiagPro.Core.Constants;

/// <summary>
/// UDS Service Identifiers per ISO 14229-1.
/// </summary>
public static class UdsServiceIds
{
    // ============================================
    // Diagnostic and Communication Management
    // ============================================

    /// <summary>DiagnosticSessionControl (0x10)</summary>
    public const byte DiagnosticSessionControl = 0x10;

    /// <summary>ECUReset (0x11)</summary>
    public const byte EcuReset = 0x11;

    /// <summary>SecurityAccess (0x27)</summary>
    public const byte SecurityAccess = 0x27;

    /// <summary>CommunicationControl (0x28)</summary>
    public const byte CommunicationControl = 0x28;

    /// <summary>TesterPresent (0x3E)</summary>
    public const byte TesterPresent = 0x3E;

    /// <summary>AccessTimingParameter (0x83)</summary>
    public const byte AccessTimingParameter = 0x83;

    /// <summary>SecuredDataTransmission (0x84)</summary>
    public const byte SecuredDataTransmission = 0x84;

    /// <summary>ControlDTCSetting (0x85)</summary>
    public const byte ControlDTCSetting = 0x85;

    /// <summary>ResponseOnEvent (0x86)</summary>
    public const byte ResponseOnEvent = 0x86;

    /// <summary>LinkControl (0x87)</summary>
    public const byte LinkControl = 0x87;

    // ============================================
    // Data Transmission
    // ============================================

    /// <summary>ReadDataByIdentifier (0x22)</summary>
    public const byte ReadDataByIdentifier = 0x22;

    /// <summary>ReadMemoryByAddress (0x23)</summary>
    public const byte ReadMemoryByAddress = 0x23;

    /// <summary>ReadScalingDataByIdentifier (0x24)</summary>
    public const byte ReadScalingDataByIdentifier = 0x24;

    /// <summary>ReadDataByPeriodicIdentifier (0x2A)</summary>
    public const byte ReadDataByPeriodicIdentifier = 0x2A;

    /// <summary>DynamicallyDefineDataIdentifier (0x2C)</summary>
    public const byte DynamicallyDefineDataIdentifier = 0x2C;

    /// <summary>WriteDataByIdentifier (0x2E)</summary>
    public const byte WriteDataByIdentifier = 0x2E;

    /// <summary>WriteMemoryByAddress (0x3D)</summary>
    public const byte WriteMemoryByAddress = 0x3D;

    // ============================================
    // Stored Data Transmission
    // ============================================

    /// <summary>ClearDiagnosticInformation (0x14)</summary>
    public const byte ClearDiagnosticInformation = 0x14;

    /// <summary>ReadDTCInformation (0x19)</summary>
    public const byte ReadDTCInformation = 0x19;

    // ============================================
    // Input/Output Control
    // ============================================

    /// <summary>InputOutputControlByIdentifier (0x2F)</summary>
    public const byte InputOutputControlByIdentifier = 0x2F;

    // ============================================
    // Routine
    // ============================================

    /// <summary>RoutineControl (0x31)</summary>
    public const byte RoutineControl = 0x31;

    // ============================================
    // Upload/Download
    // ============================================

    /// <summary>RequestDownload (0x34)</summary>
    public const byte RequestDownload = 0x34;

    /// <summary>RequestUpload (0x35)</summary>
    public const byte RequestUpload = 0x35;

    /// <summary>TransferData (0x36)</summary>
    public const byte TransferData = 0x36;

    /// <summary>RequestTransferExit (0x37)</summary>
    public const byte RequestTransferExit = 0x37;

    /// <summary>RequestFileTransfer (0x38)</summary>
    public const byte RequestFileTransfer = 0x38;

    // ============================================
    // Response
    // ============================================

    /// <summary>NegativeResponse (0x7F)</summary>
    public const byte NegativeResponse = 0x7F;

    /// <summary>
    /// Gets the positive response SID for a request SID.
    /// </summary>
    /// <param name="requestSid">The request SID.</param>
    /// <returns>The positive response SID (request + 0x40).</returns>
    public static byte GetPositiveResponseSid(byte requestSid) => (byte)(requestSid + 0x40);

    /// <summary>
    /// Checks if a response is a positive response for the given request.
    /// </summary>
    /// <param name="requestSid">The request SID.</param>
    /// <param name="responseSid">The response SID.</param>
    /// <returns>True if positive response.</returns>
    public static bool IsPositiveResponse(byte requestSid, byte responseSid) =>
        responseSid == GetPositiveResponseSid(requestSid);
}

/// <summary>
/// UDS Session Types per ISO 14229-1.
/// </summary>
public static class UdsSessionTypes
{
    /// <summary>Default session (0x01)</summary>
    public const byte DefaultSession = 0x01;

    /// <summary>Programming session (0x02)</summary>
    public const byte ProgrammingSession = 0x02;

    /// <summary>Extended diagnostic session (0x03)</summary>
    public const byte ExtendedDiagnosticSession = 0x03;

    /// <summary>Safety system diagnostic session (0x04)</summary>
    public const byte SafetySystemSession = 0x04;
}

/// <summary>
/// Common Data Identifiers (DIDs) per ISO 14229-1.
/// </summary>
public static class CommonDataIdentifiers
{
    /// <summary>VIN (0xF190)</summary>
    public const ushort VIN = 0xF190;

    /// <summary>ECU Manufacturing Date (0xF18B)</summary>
    public const ushort ManufacturingDate = 0xF18B;

    /// <summary>ECU Serial Number (0xF18C)</summary>
    public const ushort EcuSerialNumber = 0xF18C;

    /// <summary>Vehicle Manufacturer ECU Software Number (0xF188)</summary>
    public const ushort SoftwareNumber = 0xF188;

    /// <summary>Vehicle Manufacturer ECU Software Version (0xF189)</summary>
    public const ushort SoftwareVersion = 0xF189;

    /// <summary>System Supplier ECU Hardware Number (0xF192)</summary>
    public const ushort HardwareNumber = 0xF192;

    /// <summary>System Supplier ECU Hardware Version (0xF193)</summary>
    public const ushort HardwareVersion = 0xF193;

    /// <summary>ECU Manufacturer (0xF18A)</summary>
    public const ushort EcuManufacturer = 0xF18A;

    /// <summary>ODX File Identification (0xF19E)</summary>
    public const ushort OdxFileId = 0xF19E;
}
