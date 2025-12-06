// File: AutoDiagPro.Communication/J2534/J2534Wrapper.cs

namespace AutoDiagPro.Communication.J2534;

using System.Runtime.InteropServices;
using AutoDiagPro.Communication.J2534.Native;
using AutoDiagPro.Core.Exceptions;
using Microsoft.Extensions.Logging;

/// <summary>
/// Wrapper for J2534 DLL providing managed access to PassThru functions.
/// Dynamically loads J2534 DLLs at runtime for device-specific implementations.
/// </summary>
public sealed class J2534Wrapper : IDisposable
{
    private readonly ILogger<J2534Wrapper>? _logger;
    private IntPtr _libraryHandle;
    private bool _isLoaded;
    private string? _loadedLibraryPath;

    // Cached delegates
    private J2534Native.PassThruOpenDelegate? _passThruOpen;
    private J2534Native.PassThruCloseDelegate? _passThruClose;
    private J2534Native.PassThruConnectDelegate? _passThruConnect;
    private J2534Native.PassThruDisconnectDelegate? _passThruDisconnect;
    private J2534Native.PassThruReadMsgsDelegate? _passThruReadMsgs;
    private J2534Native.PassThruWriteMsgsDelegate? _passThruWriteMsgs;
    private J2534Native.PassThruStartPeriodicMsgDelegate? _passThruStartPeriodicMsg;
    private J2534Native.PassThruStopPeriodicMsgDelegate? _passThruStopPeriodicMsg;
    private J2534Native.PassThruStartMsgFilterDelegate? _passThruStartMsgFilter;
    private J2534Native.PassThruStopMsgFilterDelegate? _passThruStopMsgFilter;
    private J2534Native.PassThruSetProgrammingVoltageDelegate? _passThruSetProgrammingVoltage;
    private J2534Native.PassThruReadVersionDelegate? _passThruReadVersion;
    private J2534Native.PassThruGetLastErrorDelegate? _passThruGetLastError;
    private J2534Native.PassThruIoctlDelegate? _passThruIoctl;

    /// <summary>
    /// Gets a value indicating whether a library is loaded.
    /// </summary>
    public bool IsLoaded => _isLoaded;

    /// <summary>
    /// Gets the path of the currently loaded library.
    /// </summary>
    public string? LoadedLibraryPath => _loadedLibraryPath;

    /// <summary>
    /// Initializes a new instance of the <see cref="J2534Wrapper"/> class.
    /// </summary>
    /// <param name="logger">Optional logger.</param>
    public J2534Wrapper(ILogger<J2534Wrapper>? logger = null)
    {
        _logger = logger;
    }

    /// <summary>
    /// Loads an J2534 DLL from the specified path.
    /// </summary>
    /// <param name="dllPath">Path to the J2534 DLL.</param>
    /// <returns>True if loaded successfully.</returns>
    /// <exception cref="FileNotFoundException">DLL file not found.</exception>
    /// <exception cref="VciException">Failed to load DLL or bind functions.</exception>
    public bool LoadLibrary(string dllPath)
    {
        if (_isLoaded)
        {
            UnloadLibrary();
        }

        if (!File.Exists(dllPath))
        {
            throw new FileNotFoundException($"J2534 DLL not found: {dllPath}", dllPath);
        }

        try
        {
            _libraryHandle = NativeLibrary.Load(dllPath);

            if (_libraryHandle == IntPtr.Zero)
            {
                throw new VciException($"Failed to load library: {dllPath}");
            }

            BindFunctions();
            _loadedLibraryPath = dllPath;
            _isLoaded = true;

            _logger?.LogInformation("Loaded J2534 library: {Path}", dllPath);
            return true;
        }
        catch (Exception ex) when (ex is not VciException)
        {
            _logger?.LogError(ex, "Failed to load J2534 library: {Path}", dllPath);
            throw new VciException($"Failed to load J2534 library: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Unloads the currently loaded library.
    /// </summary>
    public void UnloadLibrary()
    {
        if (_libraryHandle != IntPtr.Zero)
        {
            NativeLibrary.Free(_libraryHandle);
            _libraryHandle = IntPtr.Zero;
        }

        ClearDelegates();
        _isLoaded = false;
        _loadedLibraryPath = null;

        _logger?.LogInformation("Unloaded J2534 library");
    }

    private void BindFunctions()
    {
        _passThruOpen = GetDelegate<J2534Native.PassThruOpenDelegate>("PassThruOpen");
        _passThruClose = GetDelegate<J2534Native.PassThruCloseDelegate>("PassThruClose");
        _passThruConnect = GetDelegate<J2534Native.PassThruConnectDelegate>("PassThruConnect");
        _passThruDisconnect = GetDelegate<J2534Native.PassThruDisconnectDelegate>("PassThruDisconnect");
        _passThruReadMsgs = GetDelegate<J2534Native.PassThruReadMsgsDelegate>("PassThruReadMsgs");
        _passThruWriteMsgs = GetDelegate<J2534Native.PassThruWriteMsgsDelegate>("PassThruWriteMsgs");
        _passThruStartPeriodicMsg = GetDelegate<J2534Native.PassThruStartPeriodicMsgDelegate>("PassThruStartPeriodicMsg");
        _passThruStopPeriodicMsg = GetDelegate<J2534Native.PassThruStopPeriodicMsgDelegate>("PassThruStopPeriodicMsg");
        _passThruStartMsgFilter = GetDelegate<J2534Native.PassThruStartMsgFilterDelegate>("PassThruStartMsgFilter");
        _passThruStopMsgFilter = GetDelegate<J2534Native.PassThruStopMsgFilterDelegate>("PassThruStopMsgFilter");
        _passThruSetProgrammingVoltage = GetDelegate<J2534Native.PassThruSetProgrammingVoltageDelegate>("PassThruSetProgrammingVoltage");
        _passThruReadVersion = GetDelegate<J2534Native.PassThruReadVersionDelegate>("PassThruReadVersion");
        _passThruGetLastError = GetDelegate<J2534Native.PassThruGetLastErrorDelegate>("PassThruGetLastError");
        _passThruIoctl = GetDelegate<J2534Native.PassThruIoctlDelegate>("PassThruIoctl");
    }

    private T GetDelegate<T>(string functionName) where T : Delegate
    {
        if (!NativeLibrary.TryGetExport(_libraryHandle, functionName, out var address))
        {
            throw new VciException($"Function not found in J2534 DLL: {functionName}");
        }

        return Marshal.GetDelegateForFunctionPointer<T>(address);
    }

    private void ClearDelegates()
    {
        _passThruOpen = null;
        _passThruClose = null;
        _passThruConnect = null;
        _passThruDisconnect = null;
        _passThruReadMsgs = null;
        _passThruWriteMsgs = null;
        _passThruStartPeriodicMsg = null;
        _passThruStopPeriodicMsg = null;
        _passThruStartMsgFilter = null;
        _passThruStopMsgFilter = null;
        _passThruSetProgrammingVoltage = null;
        _passThruReadVersion = null;
        _passThruGetLastError = null;
        _passThruIoctl = null;
    }

    private void EnsureLoaded()
    {
        if (!_isLoaded)
        {
            throw new InvalidOperationException("J2534 library not loaded. Call LoadLibrary first.");
        }
    }

    #region PassThru API Methods

    /// <summary>
    /// Opens a connection to the J2534 device.
    /// </summary>
    /// <param name="deviceName">Optional device name (null for default).</param>
    /// <returns>Device ID.</returns>
    public uint Open(string? deviceName = null)
    {
        EnsureLoaded();

        var namePtr = deviceName != null ? Marshal.StringToHGlobalAnsi(deviceName) : IntPtr.Zero;

        try
        {
            var result = _passThruOpen!(namePtr, out uint deviceId);
            CheckResult(result, "PassThruOpen");
            _logger?.LogDebug("Opened device: {DeviceId}", deviceId);
            return deviceId;
        }
        finally
        {
            if (namePtr != IntPtr.Zero)
            {
                Marshal.FreeHGlobal(namePtr);
            }
        }
    }

    /// <summary>
    /// Closes the connection to the J2534 device.
    /// </summary>
    /// <param name="deviceId">Device ID.</param>
    public void Close(uint deviceId)
    {
        EnsureLoaded();

        var result = _passThruClose!(deviceId);
        CheckResult(result, "PassThruClose");
        _logger?.LogDebug("Closed device: {DeviceId}", deviceId);
    }

    /// <summary>
    /// Connects a protocol channel.
    /// </summary>
    /// <param name="deviceId">Device ID.</param>
    /// <param name="protocolId">Protocol ID.</param>
    /// <param name="flags">Connection flags.</param>
    /// <param name="baudRate">Baud rate.</param>
    /// <returns>Channel ID.</returns>
    public uint Connect(uint deviceId, uint protocolId, uint flags, uint baudRate)
    {
        EnsureLoaded();

        var result = _passThruConnect!(deviceId, protocolId, flags, baudRate, out uint channelId);
        CheckResult(result, "PassThruConnect");

        _logger?.LogDebug("Connected channel: {ChannelId} Protocol: {Protocol} Baud: {BaudRate}",
            channelId, J2534Native.GetProtocolName(protocolId), baudRate);

        return channelId;
    }

    /// <summary>
    /// Disconnects a protocol channel.
    /// </summary>
    /// <param name="channelId">Channel ID.</param>
    public void Disconnect(uint channelId)
    {
        EnsureLoaded();

        var result = _passThruDisconnect!(channelId);
        CheckResult(result, "PassThruDisconnect");
        _logger?.LogDebug("Disconnected channel: {ChannelId}", channelId);
    }

    /// <summary>
    /// Reads messages from a channel.
    /// </summary>
    /// <param name="channelId">Channel ID.</param>
    /// <param name="timeout">Timeout in milliseconds.</param>
    /// <param name="maxMessages">Maximum messages to read.</param>
    /// <returns>Array of received messages.</returns>
    public PASSTHRU_MSG[] ReadMessages(uint channelId, uint timeout, uint maxMessages = 1)
    {
        EnsureLoaded();

        var msgPtr = J2534Marshal.AllocateMessageArray((int)maxMessages);
        var numMsgs = maxMessages;

        try
        {
            // Initialize message buffers
            for (int i = 0; i < maxMessages; i++)
            {
                J2534Marshal.WriteMessage(msgPtr, PASSTHRU_MSG.Create(), i);
            }

            var result = _passThruReadMsgs!(channelId, msgPtr, ref numMsgs, timeout);

            // ERR_BUFFER_EMPTY is not an error, just means no messages
            if (result == J2534Native.ERR_BUFFER_EMPTY || result == J2534Native.ERR_TIMEOUT)
            {
                return Array.Empty<PASSTHRU_MSG>();
            }

            CheckResult(result, "PassThruReadMsgs");

            var messages = new PASSTHRU_MSG[numMsgs];
            for (int i = 0; i < numMsgs; i++)
            {
                messages[i] = J2534Marshal.ReadMessage(msgPtr, i);
            }

            return messages;
        }
        finally
        {
            J2534Marshal.Free(msgPtr);
        }
    }

    /// <summary>
    /// Writes messages to a channel.
    /// </summary>
    /// <param name="channelId">Channel ID.</param>
    /// <param name="messages">Messages to write.</param>
    /// <param name="timeout">Timeout in milliseconds.</param>
    /// <returns>Number of messages sent.</returns>
    public uint WriteMessages(uint channelId, PASSTHRU_MSG[] messages, uint timeout)
    {
        EnsureLoaded();

        var msgPtr = J2534Marshal.AllocateMessageArray(messages.Length);
        var numMsgs = (uint)messages.Length;

        try
        {
            for (int i = 0; i < messages.Length; i++)
            {
                J2534Marshal.WriteMessage(msgPtr, messages[i], i);
            }

            var result = _passThruWriteMsgs!(channelId, msgPtr, ref numMsgs, timeout);
            CheckResult(result, "PassThruWriteMsgs");

            return numMsgs;
        }
        finally
        {
            J2534Marshal.Free(msgPtr);
        }
    }

    /// <summary>
    /// Starts a message filter.
    /// </summary>
    /// <param name="channelId">Channel ID.</param>
    /// <param name="filterType">Filter type.</param>
    /// <param name="mask">Mask message.</param>
    /// <param name="pattern">Pattern message.</param>
    /// <param name="flowControl">Flow control message (for ISO-TP).</param>
    /// <returns>Filter ID.</returns>
    public uint StartMsgFilter(uint channelId, uint filterType, PASSTHRU_MSG mask, PASSTHRU_MSG pattern, PASSTHRU_MSG? flowControl = null)
    {
        EnsureLoaded();

        var maskPtr = J2534Marshal.AllocateMessage(mask);
        var patternPtr = J2534Marshal.AllocateMessage(pattern);
        var flowPtr = flowControl.HasValue ? J2534Marshal.AllocateMessage(flowControl.Value) : IntPtr.Zero;

        try
        {
            var result = _passThruStartMsgFilter!(channelId, filterType, maskPtr, patternPtr, flowPtr, out uint filterId);
            CheckResult(result, "PassThruStartMsgFilter");

            _logger?.LogDebug("Started filter: {FilterId} on channel: {ChannelId}", filterId, channelId);
            return filterId;
        }
        finally
        {
            J2534Marshal.Free(maskPtr);
            J2534Marshal.Free(patternPtr);
            if (flowPtr != IntPtr.Zero) J2534Marshal.Free(flowPtr);
        }
    }

    /// <summary>
    /// Stops a message filter.
    /// </summary>
    /// <param name="channelId">Channel ID.</param>
    /// <param name="filterId">Filter ID.</param>
    public void StopMsgFilter(uint channelId, uint filterId)
    {
        EnsureLoaded();

        var result = _passThruStopMsgFilter!(channelId, filterId);
        CheckResult(result, "PassThruStopMsgFilter");
    }

    /// <summary>
    /// Reads the battery voltage.
    /// </summary>
    /// <param name="deviceId">Device ID.</param>
    /// <returns>Battery voltage in volts.</returns>
    public double ReadBatteryVoltage(uint deviceId)
    {
        EnsureLoaded();

        var voltagePtr = Marshal.AllocHGlobal(sizeof(uint));

        try
        {
            var result = _passThruIoctl!(deviceId, J2534Native.READ_VBATT, IntPtr.Zero, voltagePtr);
            CheckResult(result, "PassThruIoctl(READ_VBATT)");

            var millivolts = Marshal.ReadInt32(voltagePtr);
            return millivolts / 1000.0;
        }
        finally
        {
            Marshal.FreeHGlobal(voltagePtr);
        }
    }

    /// <summary>
    /// Reads version information from the device.
    /// </summary>
    /// <param name="deviceId">Device ID.</param>
    /// <returns>Tuple of (FirmwareVersion, DllVersion, ApiVersion).</returns>
    public (string Firmware, string Dll, string Api) ReadVersion(uint deviceId)
    {
        EnsureLoaded();

        var firmwarePtr = J2534Marshal.AllocateStringBuffer();
        var dllPtr = J2534Marshal.AllocateStringBuffer();
        var apiPtr = J2534Marshal.AllocateStringBuffer();

        try
        {
            var result = _passThruReadVersion!(deviceId, firmwarePtr, dllPtr, apiPtr);
            CheckResult(result, "PassThruReadVersion");

            return (
                J2534Marshal.ReadString(firmwarePtr) ?? "",
                J2534Marshal.ReadString(dllPtr) ?? "",
                J2534Marshal.ReadString(apiPtr) ?? ""
            );
        }
        finally
        {
            J2534Marshal.Free(firmwarePtr);
            J2534Marshal.Free(dllPtr);
            J2534Marshal.Free(apiPtr);
        }
    }

    /// <summary>
    /// Gets the last error description.
    /// </summary>
    /// <returns>Error description.</returns>
    public string GetLastError()
    {
        EnsureLoaded();

        var errorPtr = J2534Marshal.AllocateStringBuffer(512);

        try
        {
            _passThruGetLastError!(errorPtr);
            return J2534Marshal.ReadString(errorPtr) ?? "Unknown error";
        }
        finally
        {
            J2534Marshal.Free(errorPtr);
        }
    }

    /// <summary>
    /// Performs an IOCTL operation.
    /// </summary>
    /// <param name="channelId">Channel ID (or device ID for some operations).</param>
    /// <param name="ioctlId">IOCTL ID.</param>
    /// <param name="input">Input parameter pointer.</param>
    /// <param name="output">Output parameter pointer.</param>
    public void Ioctl(uint channelId, uint ioctlId, IntPtr input = default, IntPtr output = default)
    {
        EnsureLoaded();

        var result = _passThruIoctl!(channelId, ioctlId, input, output);
        CheckResult(result, $"PassThruIoctl(0x{ioctlId:X2})");
    }

    /// <summary>
    /// Clears the receive buffer.
    /// </summary>
    /// <param name="channelId">Channel ID.</param>
    public void ClearRxBuffer(uint channelId)
    {
        Ioctl(channelId, J2534Native.CLEAR_RX_BUFFER);
    }

    /// <summary>
    /// Clears the transmit buffer.
    /// </summary>
    /// <param name="channelId">Channel ID.</param>
    public void ClearTxBuffer(uint channelId)
    {
        Ioctl(channelId, J2534Native.CLEAR_TX_BUFFER);
    }

    /// <summary>
    /// Clears all message filters.
    /// </summary>
    /// <param name="channelId">Channel ID.</param>
    public void ClearMsgFilters(uint channelId)
    {
        Ioctl(channelId, J2534Native.CLEAR_MSG_FILTERS);
    }

    #endregion

    private void CheckResult(int result, string functionName)
    {
        if (result != J2534Native.STATUS_NOERROR)
        {
            var errorDesc = J2534Native.GetErrorDescription(result);
            var lastError = GetLastError();

            _logger?.LogError("J2534 {Function} failed: {Error} - {LastError}",
                functionName, errorDesc, lastError);

            throw VciException.FromJ2534Error(result, functionName);
        }
    }

    /// <summary>
    /// Disposes the wrapper and unloads the library.
    /// </summary>
    public void Dispose()
    {
        UnloadLibrary();
    }
}
