// File: AutoDiagPro.Communication/J2534/Native/J2534Structs.cs

namespace AutoDiagPro.Communication.J2534.Native;

using System.Runtime.InteropServices;

/// <summary>
/// J2534 PASSTHRU_MSG structure.
/// Contains a single message for transmission or reception.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct PASSTHRU_MSG
{
    /// <summary>Protocol ID</summary>
    public uint ProtocolID;

    /// <summary>Receive status flags</summary>
    public uint RxStatus;

    /// <summary>Transmit flags</summary>
    public uint TxFlags;

    /// <summary>Timestamp in microseconds</summary>
    public uint Timestamp;

    /// <summary>Number of valid bytes in Data</summary>
    public uint DataSize;

    /// <summary>Index of extra data (for ISO 15765)</summary>
    public uint ExtraDataIndex;

    /// <summary>Message data buffer (4128 bytes max)</summary>
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4128)]
    public byte[] Data;

    /// <summary>
    /// Creates a new PASSTHRU_MSG with initialized data buffer.
    /// </summary>
    /// <returns>Initialized message structure.</returns>
    public static PASSTHRU_MSG Create()
    {
        return new PASSTHRU_MSG
        {
            Data = new byte[4128]
        };
    }

    /// <summary>
    /// Creates a PASSTHRU_MSG for transmission.
    /// </summary>
    /// <param name="protocolId">Protocol ID.</param>
    /// <param name="data">Message data.</param>
    /// <param name="txFlags">TX flags.</param>
    /// <returns>Configured message structure.</returns>
    public static PASSTHRU_MSG CreateTx(uint protocolId, byte[] data, uint txFlags = 0)
    {
        var msg = Create();
        msg.ProtocolID = protocolId;
        msg.TxFlags = txFlags;
        msg.DataSize = (uint)data.Length;
        Array.Copy(data, msg.Data, data.Length);
        return msg;
    }

    /// <summary>
    /// Creates a PASSTHRU_MSG for transmission (alias for CreateTx).
    /// </summary>
    /// <param name="protocolId">Protocol ID.</param>
    /// <param name="data">Message data.</param>
    /// <returns>Configured message structure.</returns>
    public static PASSTHRU_MSG Create(uint protocolId, byte[] data)
    {
        return CreateTx(protocolId, data, 0);
    }

    /// <summary>
    /// Gets the actual message data.
    /// </summary>
    /// <returns>Byte array containing only valid data.</returns>
    public readonly byte[] GetData()
    {
        if (Data == null || DataSize == 0)
            return Array.Empty<byte>();

        var result = new byte[DataSize];
        Array.Copy(Data, result, DataSize);
        return result;
    }
}

/// <summary>
/// J2534 SCONFIG structure.
/// Single configuration parameter.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct SCONFIG
{
    /// <summary>Parameter ID</summary>
    public uint Parameter;

    /// <summary>Parameter value</summary>
    public uint Value;

    /// <summary>
    /// Creates a new SCONFIG.
    /// </summary>
    /// <param name="parameter">Parameter ID.</param>
    /// <param name="value">Parameter value.</param>
    public SCONFIG(uint parameter, uint value)
    {
        Parameter = parameter;
        Value = value;
    }
}

/// <summary>
/// J2534 SCONFIG_LIST structure.
/// List of configuration parameters.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct SCONFIG_LIST
{
    /// <summary>Number of parameters</summary>
    public uint NumOfParams;

    /// <summary>Pointer to SCONFIG array</summary>
    public IntPtr ConfigPtr;
}

/// <summary>
/// J2534 SBYTE_ARRAY structure.
/// Byte array structure for IOCTL operations.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct SBYTE_ARRAY
{
    /// <summary>Number of bytes</summary>
    public uint NumOfBytes;

    /// <summary>Pointer to byte array</summary>
    public IntPtr BytePtr;
}

/// <summary>
/// Helper class for marshaling J2534 structures.
/// </summary>
public static class J2534Marshal
{
    /// <summary>
    /// Size of PASSTHRU_MSG structure.
    /// </summary>
    public static readonly int PassThruMsgSize = Marshal.SizeOf<PASSTHRU_MSG>();

    /// <summary>
    /// Allocates and marshals a PASSTHRU_MSG to unmanaged memory.
    /// </summary>
    /// <param name="msg">The message to marshal.</param>
    /// <returns>Pointer to unmanaged memory.</returns>
    public static IntPtr AllocateMessage(PASSTHRU_MSG msg)
    {
        var ptr = Marshal.AllocHGlobal(PassThruMsgSize);
        Marshal.StructureToPtr(msg, ptr, false);
        return ptr;
    }

    /// <summary>
    /// Allocates an array of PASSTHRU_MSG structures.
    /// </summary>
    /// <param name="count">Number of messages.</param>
    /// <returns>Pointer to unmanaged memory.</returns>
    public static IntPtr AllocateMessageArray(int count)
    {
        return Marshal.AllocHGlobal(PassThruMsgSize * count);
    }

    /// <summary>
    /// Marshals a PASSTHRU_MSG from unmanaged memory.
    /// </summary>
    /// <param name="ptr">Pointer to unmanaged memory.</param>
    /// <param name="index">Index in array (0-based).</param>
    /// <returns>The marshaled message.</returns>
    public static PASSTHRU_MSG ReadMessage(IntPtr ptr, int index = 0)
    {
        var offset = new IntPtr(ptr.ToInt64() + (PassThruMsgSize * index));
        return Marshal.PtrToStructure<PASSTHRU_MSG>(offset);
    }

    /// <summary>
    /// Writes a PASSTHRU_MSG to unmanaged memory.
    /// </summary>
    /// <param name="ptr">Pointer to unmanaged memory.</param>
    /// <param name="msg">The message to write.</param>
    /// <param name="index">Index in array (0-based).</param>
    public static void WriteMessage(IntPtr ptr, PASSTHRU_MSG msg, int index = 0)
    {
        var offset = new IntPtr(ptr.ToInt64() + (PassThruMsgSize * index));
        Marshal.StructureToPtr(msg, offset, false);
    }

    /// <summary>
    /// Frees unmanaged memory.
    /// </summary>
    /// <param name="ptr">Pointer to free.</param>
    public static void Free(IntPtr ptr)
    {
        if (ptr != IntPtr.Zero)
        {
            Marshal.FreeHGlobal(ptr);
        }
    }

    /// <summary>
    /// Allocates a string buffer for version info.
    /// </summary>
    /// <param name="size">Buffer size.</param>
    /// <returns>Pointer to unmanaged memory.</returns>
    public static IntPtr AllocateStringBuffer(int size = 256)
    {
        return Marshal.AllocHGlobal(size);
    }

    /// <summary>
    /// Reads an ANSI string from unmanaged memory.
    /// </summary>
    /// <param name="ptr">Pointer to string.</param>
    /// <returns>Managed string.</returns>
    public static string? ReadString(IntPtr ptr)
    {
        return ptr == IntPtr.Zero ? null : Marshal.PtrToStringAnsi(ptr);
    }

    /// <summary>
    /// Allocates an SCONFIG_LIST structure for IOCTL operations.
    /// </summary>
    /// <param name="configs">Array of (Parameter, Value) tuples.</param>
    /// <returns>Pointer to SCONFIG_LIST.</returns>
    public static IntPtr AllocateSConfigList((uint Parameter, uint Value)[] configs)
    {
        var configSize = Marshal.SizeOf<SCONFIG>();
        var configArraySize = configs.Length * configSize;
        var listSize = Marshal.SizeOf<SCONFIG_LIST>();

        var listPtr = Marshal.AllocHGlobal(listSize + configArraySize);
        var configArrayPtr = IntPtr.Add(listPtr, listSize);

        // Write SCONFIG array
        for (int i = 0; i < configs.Length; i++)
        {
            var sconfig = new SCONFIG(configs[i].Parameter, configs[i].Value);
            var configPtr = IntPtr.Add(configArrayPtr, i * configSize);
            Marshal.StructureToPtr(sconfig, configPtr, false);
        }

        // Write SCONFIG_LIST
        var list = new SCONFIG_LIST
        {
            NumOfParams = (uint)configs.Length,
            ConfigPtr = configArrayPtr
        };
        Marshal.StructureToPtr(list, listPtr, false);

        return listPtr;
    }

    /// <summary>
    /// Reads an SCONFIG value from an SCONFIG_LIST.
    /// </summary>
    /// <param name="listPtr">Pointer to SCONFIG_LIST.</param>
    /// <param name="index">Config index.</param>
    /// <returns>The value.</returns>
    public static uint ReadSConfigValue(IntPtr listPtr, int index)
    {
        var list = Marshal.PtrToStructure<SCONFIG_LIST>(listPtr);
        var configSize = Marshal.SizeOf<SCONFIG>();
        var configPtr = IntPtr.Add(list.ConfigPtr, index * configSize);
        var sconfig = Marshal.PtrToStructure<SCONFIG>(configPtr);
        return sconfig.Value;
    }

    /// <summary>
    /// Frees an SCONFIG_LIST allocated by AllocateSConfigList.
    /// </summary>
    /// <param name="ptr">Pointer to free.</param>
    public static void FreeSConfigList(IntPtr ptr)
    {
        // Our implementation allocates everything in one block
        Free(ptr);
    }
}
