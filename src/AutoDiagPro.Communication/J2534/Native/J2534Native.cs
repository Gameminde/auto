// File: AutoDiagPro.Communication/J2534/Native/J2534Native.cs

namespace AutoDiagPro.Communication.J2534.Native;

using System.Runtime.InteropServices;

/// <summary>
/// P/Invoke declarations for J2534 API (SAE J2534-1).
/// This class provides the native interface to J2534-compliant VCI devices.
/// </summary>
public static class J2534Native
{
    #region Error Codes

    /// <summary>No error (0x00)</summary>
    public const int STATUS_NOERROR = 0x00;
    /// <summary>Not supported (0x01)</summary>
    public const int ERR_NOT_SUPPORTED = 0x01;
    /// <summary>Invalid channel ID (0x02)</summary>
    public const int ERR_INVALID_CHANNEL_ID = 0x02;
    /// <summary>Invalid protocol ID (0x03)</summary>
    public const int ERR_INVALID_PROTOCOL_ID = 0x03;
    /// <summary>Null parameter (0x04)</summary>
    public const int ERR_NULL_PARAMETER = 0x04;
    /// <summary>Invalid IOCTL value (0x05)</summary>
    public const int ERR_INVALID_IOCTL_VALUE = 0x05;
    /// <summary>Invalid flags (0x06)</summary>
    public const int ERR_INVALID_FLAGS = 0x06;
    /// <summary>Failed (0x07)</summary>
    public const int ERR_FAILED = 0x07;
    /// <summary>Device not connected (0x08)</summary>
    public const int ERR_DEVICE_NOT_CONNECTED = 0x08;
    /// <summary>Timeout (0x09)</summary>
    public const int ERR_TIMEOUT = 0x09;
    /// <summary>Invalid message (0x0A)</summary>
    public const int ERR_INVALID_MSG = 0x0A;
    /// <summary>Invalid time interval (0x0B)</summary>
    public const int ERR_INVALID_TIME_INTERVAL = 0x0B;
    /// <summary>Exceeded limit (0x0C)</summary>
    public const int ERR_EXCEEDED_LIMIT = 0x0C;
    /// <summary>Invalid message ID (0x0D)</summary>
    public const int ERR_INVALID_MSG_ID = 0x0D;
    /// <summary>Device in use (0x0E)</summary>
    public const int ERR_DEVICE_IN_USE = 0x0E;
    /// <summary>Invalid IOCTL ID (0x0F)</summary>
    public const int ERR_INVALID_IOCTL_ID = 0x0F;
    /// <summary>Buffer empty (0x10)</summary>
    public const int ERR_BUFFER_EMPTY = 0x10;
    /// <summary>Buffer full (0x11)</summary>
    public const int ERR_BUFFER_FULL = 0x11;
    /// <summary>Buffer overflow (0x12)</summary>
    public const int ERR_BUFFER_OVERFLOW = 0x12;
    /// <summary>Pin invalid (0x13)</summary>
    public const int ERR_PIN_INVALID = 0x13;
    /// <summary>Channel in use (0x14)</summary>
    public const int ERR_CHANNEL_IN_USE = 0x14;
    /// <summary>Message protocol ID mismatch (0x15)</summary>
    public const int ERR_MSG_PROTOCOL_ID = 0x15;
    /// <summary>Invalid filter ID (0x16)</summary>
    public const int ERR_INVALID_FILTER_ID = 0x16;
    /// <summary>No flow control (0x17)</summary>
    public const int ERR_NO_FLOW_CONTROL = 0x17;
    /// <summary>Not unique (0x18)</summary>
    public const int ERR_NOT_UNIQUE = 0x18;
    /// <summary>Invalid baud rate (0x19)</summary>
    public const int ERR_INVALID_BAUDRATE = 0x19;
    /// <summary>Invalid device ID (0x1A)</summary>
    public const int ERR_INVALID_DEVICE_ID = 0x1A;

    #endregion

    #region Protocol IDs

    /// <summary>J1850 VPW protocol</summary>
    public const uint J1850VPW = 0x01;
    /// <summary>J1850 PWM protocol</summary>
    public const uint J1850PWM = 0x02;
    /// <summary>ISO 9141 protocol</summary>
    public const uint ISO9141 = 0x03;
    /// <summary>ISO 14230 (KWP2000) protocol</summary>
    public const uint ISO14230 = 0x04;
    /// <summary>Raw CAN protocol</summary>
    public const uint CAN = 0x05;
    /// <summary>ISO 15765 (CAN with ISO-TP) protocol</summary>
    public const uint ISO15765 = 0x06;
    /// <summary>SCI A Engine</summary>
    public const uint SCI_A_ENGINE = 0x07;
    /// <summary>SCI A Trans</summary>
    public const uint SCI_A_TRANS = 0x08;
    /// <summary>SCI B Engine</summary>
    public const uint SCI_B_ENGINE = 0x09;
    /// <summary>SCI B Trans</summary>
    public const uint SCI_B_TRANS = 0x0A;

    #endregion

    #region Flags

    /// <summary>ISO 15765 frame padding</summary>
    public const uint ISO15765_FRAME_PAD = 0x00000040;
    /// <summary>CAN 29-bit extended ID</summary>
    public const uint CAN_29BIT_ID = 0x00000100;
    /// <summary>ISO 15765 extended addressing</summary>
    public const uint ISO15765_ADDR_TYPE = 0x00000080;
    /// <summary>ISO 15765 extended addressing (receive)</summary>
    public const uint ISO15765_EXT_ADDR = 0x00000080;
    /// <summary>TX indication flag</summary>
    public const uint TX_MSG_TYPE = 0x00000001;
    /// <summary>Start of frame indication</summary>
    public const uint START_OF_MESSAGE = 0x00000002;
    /// <summary>ISO 15765 first frame indication</summary>
    public const uint ISO15765_FIRST_FRAME = 0x00000002;
    /// <summary>RX break indication</summary>
    public const uint RX_BREAK = 0x00000004;
    /// <summary>TX done indication</summary>
    public const uint TX_DONE = 0x00000008;
    /// <summary>ISO 15765 padding error</summary>
    public const uint ISO15765_PADDING_ERROR = 0x00000010;

    #endregion

    #region Filter Types

    /// <summary>Pass filter</summary>
    public const uint PASS_FILTER = 0x01;
    /// <summary>Block filter</summary>
    public const uint BLOCK_FILTER = 0x02;
    /// <summary>Flow control filter (for ISO-TP)</summary>
    public const uint FLOW_CONTROL_FILTER = 0x03;

    #endregion

    #region IOCTL IDs

    /// <summary>Get configuration</summary>
    public const uint GET_CONFIG = 0x01;
    /// <summary>Set configuration</summary>
    public const uint SET_CONFIG = 0x02;
    /// <summary>Read battery voltage</summary>
    public const uint READ_VBATT = 0x03;
    /// <summary>Five baud init</summary>
    public const uint FIVE_BAUD_INIT = 0x04;
    /// <summary>Fast init (ISO 14230)</summary>
    public const uint FAST_INIT = 0x05;
    /// <summary>Clear TX buffer</summary>
    public const uint CLEAR_TX_BUFFER = 0x07;
    /// <summary>Clear RX buffer</summary>
    public const uint CLEAR_RX_BUFFER = 0x08;
    /// <summary>Clear periodic messages</summary>
    public const uint CLEAR_PERIODIC_MSGS = 0x09;
    /// <summary>Clear message filters</summary>
    public const uint CLEAR_MSG_FILTERS = 0x0A;
    /// <summary>Clear functional message lookup table</summary>
    public const uint CLEAR_FUNCT_MSG_LOOKUP_TABLE = 0x0B;
    /// <summary>Add to functional message lookup table</summary>
    public const uint ADD_TO_FUNCT_MSG_LOOKUP_TABLE = 0x0C;
    /// <summary>Delete from functional message lookup table</summary>
    public const uint DELETE_FROM_FUNCT_MSG_LOOKUP_TABLE = 0x0D;
    /// <summary>Read programming voltage</summary>
    public const uint READ_PROG_VOLTAGE = 0x0E;

    #endregion

    #region Config Parameter IDs

    /// <summary>Data rate</summary>
    public const uint DATA_RATE = 0x01;
    /// <summary>Loopback</summary>
    public const uint LOOPBACK = 0x03;
    /// <summary>Node address</summary>
    public const uint NODE_ADDRESS = 0x04;
    /// <summary>Network line</summary>
    public const uint NETWORK_LINE = 0x05;
    /// <summary>P1 minimum</summary>
    public const uint P1_MIN = 0x06;
    /// <summary>P1 maximum</summary>
    public const uint P1_MAX = 0x07;
    /// <summary>P2 minimum</summary>
    public const uint P2_MIN = 0x08;
    /// <summary>P2 maximum (ECU response timeout)</summary>
    public const uint P2_MAX = 0x09;
    /// <summary>P3 minimum</summary>
    public const uint P3_MIN = 0x0A;
    /// <summary>P3 maximum</summary>
    public const uint P3_MAX = 0x0B;
    /// <summary>P4 minimum</summary>
    public const uint P4_MIN = 0x0C;
    /// <summary>P4 maximum</summary>
    public const uint P4_MAX = 0x0D;
    /// <summary>W1</summary>
    public const uint W1 = 0x0E;
    /// <summary>W2</summary>
    public const uint W2 = 0x0F;
    /// <summary>W3</summary>
    public const uint W3 = 0x10;
    /// <summary>W4</summary>
    public const uint W4 = 0x11;
    /// <summary>W5</summary>
    public const uint W5 = 0x12;
    /// <summary>TIDLE</summary>
    public const uint TIDLE = 0x13;
    /// <summary>TINIL</summary>
    public const uint TINIL = 0x14;
    /// <summary>TWUP</summary>
    public const uint TWUP = 0x15;
    /// <summary>Parity</summary>
    public const uint PARITY = 0x16;
    /// <summary>Bit sample point</summary>
    public const uint BIT_SAMPLE_POINT = 0x17;
    /// <summary>Sync jump width</summary>
    public const uint SYNC_JUMP_WIDTH = 0x18;
    /// <summary>W0</summary>
    public const uint W0 = 0x19;
    /// <summary>T1 maximum</summary>
    public const uint T1_MAX = 0x1A;
    /// <summary>T2 maximum</summary>
    public const uint T2_MAX = 0x1B;
    /// <summary>T4 maximum</summary>
    public const uint T4_MAX = 0x1C;
    /// <summary>T5 maximum</summary>
    public const uint T5_MAX = 0x1D;
    /// <summary>ISO 15765 block size</summary>
    public const uint ISO15765_BS = 0x1E;
    /// <summary>ISO 15765 separation time minimum</summary>
    public const uint ISO15765_STMIN = 0x1F;
    /// <summary>Data bits</summary>
    public const uint DATA_BITS = 0x20;
    /// <summary>Five baud mod</summary>
    public const uint FIVE_BAUD_MOD = 0x21;
    /// <summary>Block size TX</summary>
    public const uint BS_TX = 0x22;
    /// <summary>Separation time minimum TX</summary>
    public const uint STMIN_TX = 0x23;
    /// <summary>T3 maximum</summary>
    public const uint T3_MAX = 0x24;
    /// <summary>ISO 15765 wait frame maximum</summary>
    public const uint ISO15765_WFT_MAX = 0x25;

    #endregion

    #region Delegate Types

    /// <summary>PassThruOpen delegate</summary>
    public delegate int PassThruOpenDelegate(IntPtr pName, out uint pDeviceID);

    /// <summary>PassThruClose delegate</summary>
    public delegate int PassThruCloseDelegate(uint DeviceID);

    /// <summary>PassThruConnect delegate</summary>
    public delegate int PassThruConnectDelegate(
        uint DeviceID,
        uint ProtocolID,
        uint Flags,
        uint BaudRate,
        out uint pChannelID);

    /// <summary>PassThruDisconnect delegate</summary>
    public delegate int PassThruDisconnectDelegate(uint ChannelID);

    /// <summary>PassThruReadMsgs delegate</summary>
    public delegate int PassThruReadMsgsDelegate(
        uint ChannelID,
        IntPtr pMsg,
        ref uint pNumMsgs,
        uint Timeout);

    /// <summary>PassThruWriteMsgs delegate</summary>
    public delegate int PassThruWriteMsgsDelegate(
        uint ChannelID,
        IntPtr pMsg,
        ref uint pNumMsgs,
        uint Timeout);

    /// <summary>PassThruStartPeriodicMsg delegate</summary>
    public delegate int PassThruStartPeriodicMsgDelegate(
        uint ChannelID,
        IntPtr pMsg,
        out uint pMsgID,
        uint TimeInterval);

    /// <summary>PassThruStopPeriodicMsg delegate</summary>
    public delegate int PassThruStopPeriodicMsgDelegate(uint ChannelID, uint MsgID);

    /// <summary>PassThruStartMsgFilter delegate</summary>
    public delegate int PassThruStartMsgFilterDelegate(
        uint ChannelID,
        uint FilterType,
        IntPtr pMaskMsg,
        IntPtr pPatternMsg,
        IntPtr pFlowControlMsg,
        out uint pFilterID);

    /// <summary>PassThruStopMsgFilter delegate</summary>
    public delegate int PassThruStopMsgFilterDelegate(uint ChannelID, uint FilterID);

    /// <summary>PassThruSetProgrammingVoltage delegate</summary>
    public delegate int PassThruSetProgrammingVoltageDelegate(
        uint DeviceID,
        uint PinNumber,
        uint Voltage);

    /// <summary>PassThruReadVersion delegate</summary>
    public delegate int PassThruReadVersionDelegate(
        uint DeviceID,
        IntPtr pFirmwareVersion,
        IntPtr pDllVersion,
        IntPtr pApiVersion);

    /// <summary>PassThruGetLastError delegate</summary>
    public delegate int PassThruGetLastErrorDelegate(IntPtr pErrorDescription);

    /// <summary>PassThruIoctl delegate</summary>
    public delegate int PassThruIoctlDelegate(
        uint ChannelID,
        uint IoctlID,
        IntPtr pInput,
        IntPtr pOutput);

    #endregion

    #region Helper Methods

    /// <summary>
    /// Gets the error description for a J2534 error code.
    /// </summary>
    /// <param name="errorCode">The error code.</param>
    /// <returns>Error description string.</returns>
    public static string GetErrorDescription(int errorCode)
    {
        return errorCode switch
        {
            STATUS_NOERROR => "No error",
            ERR_NOT_SUPPORTED => "Not supported",
            ERR_INVALID_CHANNEL_ID => "Invalid channel ID",
            ERR_INVALID_PROTOCOL_ID => "Invalid protocol ID",
            ERR_NULL_PARAMETER => "Null parameter",
            ERR_INVALID_IOCTL_VALUE => "Invalid IOCTL value",
            ERR_INVALID_FLAGS => "Invalid flags",
            ERR_FAILED => "Failed",
            ERR_DEVICE_NOT_CONNECTED => "Device not connected",
            ERR_TIMEOUT => "Timeout",
            ERR_INVALID_MSG => "Invalid message",
            ERR_INVALID_TIME_INTERVAL => "Invalid time interval",
            ERR_EXCEEDED_LIMIT => "Exceeded limit",
            ERR_INVALID_MSG_ID => "Invalid message ID",
            ERR_DEVICE_IN_USE => "Device in use",
            ERR_INVALID_IOCTL_ID => "Invalid IOCTL ID",
            ERR_BUFFER_EMPTY => "Buffer empty",
            ERR_BUFFER_FULL => "Buffer full",
            ERR_BUFFER_OVERFLOW => "Buffer overflow",
            ERR_PIN_INVALID => "Pin invalid",
            ERR_CHANNEL_IN_USE => "Channel in use",
            ERR_MSG_PROTOCOL_ID => "Message protocol ID mismatch",
            ERR_INVALID_FILTER_ID => "Invalid filter ID",
            ERR_NO_FLOW_CONTROL => "No flow control",
            ERR_NOT_UNIQUE => "Not unique",
            ERR_INVALID_BAUDRATE => "Invalid baud rate",
            ERR_INVALID_DEVICE_ID => "Invalid device ID",
            _ => $"Unknown error (0x{errorCode:X2})"
        };
    }

    /// <summary>
    /// Gets the protocol name for a protocol ID.
    /// </summary>
    /// <param name="protocolId">The protocol ID.</param>
    /// <returns>Protocol name string.</returns>
    public static string GetProtocolName(uint protocolId)
    {
        return protocolId switch
        {
            J1850VPW => "J1850 VPW",
            J1850PWM => "J1850 PWM",
            ISO9141 => "ISO 9141",
            ISO14230 => "ISO 14230 (KWP2000)",
            CAN => "CAN",
            ISO15765 => "ISO 15765 (CAN ISO-TP)",
            SCI_A_ENGINE => "SCI A Engine",
            SCI_A_TRANS => "SCI A Trans",
            SCI_B_ENGINE => "SCI B Engine",
            SCI_B_TRANS => "SCI B Trans",
            _ => $"Unknown (0x{protocolId:X2})"
        };
    }

    #endregion
}
