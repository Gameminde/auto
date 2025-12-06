// File: AutoDiagPro.Communication/VCI/VciManager.cs

namespace AutoDiagPro.Communication.VCI;

using Microsoft.Win32;
using Microsoft.Extensions.Logging;

/// <summary>
/// Manages VCI device discovery and enumeration.
/// Scans Windows Registry for installed J2534 devices.
/// </summary>
public class VciManager
{
    private const string J2534RegistryPath = @"SOFTWARE\PassThruSupport.04.04";
    private const string J2534RegistryPathWow64 = @"SOFTWARE\WOW6432Node\PassThruSupport.04.04";

    private readonly ILogger<VciManager>? _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="VciManager"/> class.
    /// </summary>
    /// <param name="logger">Optional logger.</param>
    public VciManager(ILogger<VciManager>? logger = null)
    {
        _logger = logger;
    }

    /// <summary>
    /// Scans for installed J2534 devices.
    /// </summary>
    /// <returns>List of discovered devices.</returns>
    public IReadOnlyList<VciDeviceInfo> ScanForDevices()
    {
        var devices = new List<VciDeviceInfo>();

        // Try 64-bit registry
        ScanRegistry(RegistryView.Registry64, J2534RegistryPath, devices);

        // Try 32-bit registry (WOW64)  
        ScanRegistry(RegistryView.Registry32, J2534RegistryPath, devices);
        ScanRegistry(RegistryView.Registry64, J2534RegistryPathWow64, devices);

        _logger?.LogInformation("Found {Count} J2534 device(s)", devices.Count);

        return devices;
    }

    private void ScanRegistry(RegistryView view, string path, List<VciDeviceInfo> devices)
    {
        try
        {
            using var baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view);
            using var j2534Key = baseKey.OpenSubKey(path);

            if (j2534Key == null)
            {
                return;
            }

            foreach (var deviceKeyName in j2534Key.GetSubKeyNames())
            {
                try
                {
                    using var deviceKey = j2534Key.OpenSubKey(deviceKeyName);
                    if (deviceKey == null) continue;

                    var device = ReadDeviceInfo(deviceKey, deviceKeyName);
                    if (device != null && !devices.Any(d => d.FunctionLibrary == device.FunctionLibrary))
                    {
                        devices.Add(device);
                        _logger?.LogDebug("Found device: {Name} DLL: {Dll}",
                            device.Name, device.FunctionLibrary);
                    }
                }
                catch (Exception ex)
                {
                    _logger?.LogWarning(ex, "Error reading device key: {Key}", deviceKeyName);
                }
            }
        }
        catch (Exception ex)
        {
            _logger?.LogDebug(ex, "Error accessing registry path: {Path}", path);
        }
    }

    private VciDeviceInfo? ReadDeviceInfo(RegistryKey deviceKey, string keyName)
    {
        var name = deviceKey.GetValue("Name") as string;
        var vendor = deviceKey.GetValue("Vendor") as string;
        var functionLibrary = deviceKey.GetValue("FunctionLibrary") as string;
        var configApplication = deviceKey.GetValue("ConfigApplication") as string;

        if (string.IsNullOrEmpty(functionLibrary))
        {
            return null;
        }

        // Check if DLL exists
        if (!File.Exists(functionLibrary))
        {
            _logger?.LogWarning("J2534 DLL not found: {Path}", functionLibrary);
            return null;
        }

        // Read supported protocols
        var protocols = new List<string>();
        
        if (ReadBoolValue(deviceKey, "CAN")) protocols.Add("CAN");
        if (ReadBoolValue(deviceKey, "ISO15765")) protocols.Add("ISO15765");
        if (ReadBoolValue(deviceKey, "ISO14230")) protocols.Add("ISO14230");
        if (ReadBoolValue(deviceKey, "ISO9141")) protocols.Add("ISO9141");
        if (ReadBoolValue(deviceKey, "J1850VPW")) protocols.Add("J1850VPW");
        if (ReadBoolValue(deviceKey, "J1850PWM")) protocols.Add("J1850PWM");

        return new VciDeviceInfo
        {
            Name = name ?? keyName,
            Vendor = vendor ?? "Unknown",
            FunctionLibrary = functionLibrary,
            ConfigApplication = configApplication,
            SupportedProtocols = protocols,
            RegistryKeyName = keyName
        };
    }

    private static bool ReadBoolValue(RegistryKey key, string valueName)
    {
        var value = key.GetValue(valueName);
        if (value == null) return false;

        return value switch
        {
            int i => i != 0,
            string s => s == "1" || s.Equals("true", StringComparison.OrdinalIgnoreCase),
            _ => false
        };
    }

    /// <summary>
    /// Gets a device by name.
    /// </summary>
    /// <param name="name">Device name.</param>
    /// <returns>Device info if found.</returns>
    public VciDeviceInfo? GetDeviceByName(string name)
    {
        var devices = ScanForDevices();
        return devices.FirstOrDefault(d =>
            d.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Gets the first available device.
    /// </summary>
    /// <returns>First device if any found.</returns>
    public VciDeviceInfo? GetFirstDevice()
    {
        var devices = ScanForDevices();
        return devices.FirstOrDefault();
    }
}

/// <summary>
/// Information about a VCI device from the registry.
/// </summary>
public class VciDeviceInfo
{
    /// <summary>
    /// Gets or sets the device name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the vendor/manufacturer.
    /// </summary>
    public string Vendor { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the path to the J2534 DLL.
    /// </summary>
    public string FunctionLibrary { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the path to the configuration application.
    /// </summary>
    public string? ConfigApplication { get; set; }

    /// <summary>
    /// Gets or sets the registry key name.
    /// </summary>
    public string RegistryKeyName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the list of supported protocols.
    /// </summary>
    public IReadOnlyList<string> SupportedProtocols { get; set; } = new List<string>();

    /// <summary>
    /// Gets a value indicating whether CAN is supported.
    /// </summary>
    public bool SupportsCan => SupportedProtocols.Contains("CAN") ||
                               SupportedProtocols.Contains("ISO15765");

    /// <summary>
    /// Gets a value indicating whether K-Line is supported.
    /// </summary>
    public bool SupportsKLine => SupportedProtocols.Contains("ISO9141") ||
                                 SupportedProtocols.Contains("ISO14230");

    /// <summary>
    /// Returns a string representation of the device.
    /// </summary>
    public override string ToString() => $"{Name} ({Vendor})";
}
