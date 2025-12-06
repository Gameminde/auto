// File: AutoDiagPro.UI/ViewModels/ConnectionViewModel.cs

namespace AutoDiagPro.UI.ViewModels;

using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using AutoDiagPro.Core.Interfaces;
using AutoDiagPro.Core.Enums;
using AutoDiagPro.Application.Services;

/// <summary>
/// ViewModel for device connection management.
/// </summary>
public partial class ConnectionViewModel : ViewModelBase
{
    private readonly IDiagnosticService _diagnosticService;
    private readonly VciDeviceManager _deviceManager;

    private IVciDevice? _selectedDevice;
    private ProtocolType _selectedProtocol = ProtocolType.ISO15765;
    private bool _isConnected;

    /// <summary>
    /// Gets the collection of discovered devices.
    /// </summary>
    public ObservableCollection<IVciDevice> Devices { get; } = new();

    /// <summary>
    /// Gets or sets the selected device.
    /// </summary>
    public IVciDevice? SelectedDevice
    {
        get => _selectedDevice;
        set
        {
            if (SetProperty(ref _selectedDevice, value))
            {
                ConnectCommand.NotifyCanExecuteChanged();
            }
        }
    }

    /// <summary>
    /// Gets or sets the selected protocol.
    /// </summary>
    public ProtocolType SelectedProtocol
    {
        get => _selectedProtocol;
        set => SetProperty(ref _selectedProtocol, value);
    }

    /// <summary>
    /// Gets or sets whether connected.
    /// </summary>
    public bool IsConnected
    {
        get => _isConnected;
        set
        {
            if (SetProperty(ref _isConnected, value))
            {
                ConnectCommand.NotifyCanExecuteChanged();
                DisconnectCommand.NotifyCanExecuteChanged();
            }
        }
    }

    /// <summary>
    /// Gets available protocols.
    /// </summary>
    public ProtocolType[] AvailableProtocols { get; } = new[]
    {
        ProtocolType.ISO15765,
        ProtocolType.UDS,
        ProtocolType.OBD2,
        ProtocolType.KWP2000,
        ProtocolType.CAN
    };

    /// <summary>
    /// Initializes a new instance of the ConnectionViewModel.
    /// </summary>
    public ConnectionViewModel(
        IDiagnosticService diagnosticService,
        VciDeviceManager deviceManager)
    {
        _diagnosticService = diagnosticService;
        _deviceManager = deviceManager;

        _diagnosticService.ConnectionStateChanged += OnConnectionStateChanged;
    }

    /// <summary>
    /// Scan for devices.
    /// </summary>
    [RelayCommand]
    private async Task ScanDevicesAsync()
    {
        await ExecuteBusyAsync(async () =>
        {
            StatusMessage = "Scanning for devices...";
            
            var devices = await _deviceManager.ScanForDevicesAsync();
            
            Devices.Clear();
            foreach (var device in devices)
            {
                Devices.Add(device);
            }

            StatusMessage = $"Found {Devices.Count} device(s)";

            if (Devices.Count > 0)
            {
                SelectedDevice = Devices[0];
            }
        }, "Scanning...");
    }

    /// <summary>
    /// Connect to the selected device.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanConnect))]
    private async Task ConnectAsync()
    {
        if (SelectedDevice == null) return;

        await ExecuteBusyAsync(async () =>
        {
            StatusMessage = $"Connecting to {SelectedDevice.DeviceName}...";

            await _deviceManager.OpenDeviceAsync(SelectedDevice);
            await _diagnosticService.ConnectAsync(SelectedDevice, SelectedProtocol);

            StatusMessage = "Connected!";
        }, "Connecting...");
    }

    private bool CanConnect() => SelectedDevice != null && !IsConnected && !IsBusy;

    /// <summary>
    /// Disconnect from the current device.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanDisconnect))]
    private async Task DisconnectAsync()
    {
        await ExecuteBusyAsync(async () =>
        {
            StatusMessage = "Disconnecting...";
            await _diagnosticService.DisconnectAsync();
            StatusMessage = "Disconnected";
        }, "Disconnecting...");
    }

    private bool CanDisconnect() => IsConnected && !IsBusy;

    private void OnConnectionStateChanged(object? sender, Core.Events.ConnectionStateChangedEventArgs e)
    {
        IsConnected = e.IsConnected;
    }
}
