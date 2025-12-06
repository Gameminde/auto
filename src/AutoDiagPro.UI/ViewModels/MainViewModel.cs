// File: AutoDiagPro.UI/ViewModels/MainViewModel.cs

namespace AutoDiagPro.UI.ViewModels;

using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using AutoDiagPro.Core.Interfaces;
using AutoDiagPro.Core.Enums;
using AutoDiagPro.Application.Services;

/// <summary>
/// Main ViewModel for the application shell.
/// </summary>
public partial class MainViewModel : ViewModelBase
{
    private readonly IDiagnosticService _diagnosticService;
    private readonly VciDeviceManager _deviceManager;

    private ViewModelBase? _currentView;
    private string _connectionStatus = "Disconnected";
    private string _deviceName = "No Device";
    private bool _isConnected;

    /// <summary>
    /// Gets or sets the current view.
    /// </summary>
    public ViewModelBase? CurrentView
    {
        get => _currentView;
        set => SetProperty(ref _currentView, value);
    }

    /// <summary>
    /// Gets or sets the connection status text.
    /// </summary>
    public string ConnectionStatus
    {
        get => _connectionStatus;
        set => SetProperty(ref _connectionStatus, value);
    }

    /// <summary>
    /// Gets or sets the device name.
    /// </summary>
    public string DeviceName
    {
        get => _deviceName;
        set => SetProperty(ref _deviceName, value);
    }

    /// <summary>
    /// Gets or sets whether connected to a vehicle.
    /// </summary>
    public bool IsConnected
    {
        get => _isConnected;
        set => SetProperty(ref _isConnected, value);
    }

    /// <summary>
    /// Gets the connection view model.
    /// </summary>
    public ConnectionViewModel ConnectionViewModel { get; }

    /// <summary>
    /// Gets the DTC view model.
    /// </summary>
    public DtcViewModel DtcViewModel { get; }

    /// <summary>
    /// Gets the live data view model.
    /// </summary>
    public LiveDataViewModel LiveDataViewModel { get; }

    /// <summary>
    /// Initializes a new instance of the MainViewModel.
    /// </summary>
    public MainViewModel(
        IDiagnosticService diagnosticService,
        VciDeviceManager deviceManager)
    {
        _diagnosticService = diagnosticService;
        _deviceManager = deviceManager;

        // Create child view models
        ConnectionViewModel = new ConnectionViewModel(diagnosticService, deviceManager);
        DtcViewModel = new DtcViewModel(diagnosticService);
        LiveDataViewModel = new LiveDataViewModel(diagnosticService);

        // Subscribe to connection state changes
        _diagnosticService.ConnectionStateChanged += OnConnectionStateChanged;

        // Default to connection view
        CurrentView = ConnectionViewModel;
    }

    /// <summary>
    /// Navigate to connection view.
    /// </summary>
    [RelayCommand]
    private void NavigateToConnection()
    {
        CurrentView = ConnectionViewModel;
    }

    /// <summary>
    /// Navigate to DTC view.
    /// </summary>
    [RelayCommand]
    private void NavigateToDtc()
    {
        CurrentView = DtcViewModel;
    }

    /// <summary>
    /// Navigate to live data view.
    /// </summary>
    [RelayCommand]
    private void NavigateToLiveData()
    {
        CurrentView = LiveDataViewModel;
    }

    private void OnConnectionStateChanged(object? sender, Core.Events.ConnectionStateChangedEventArgs e)
    {
        IsConnected = e.IsConnected;
        ConnectionStatus = e.NewState.ToString();

        if (e.IsConnected && !string.IsNullOrEmpty(e.DeviceName))
        {
            DeviceName = e.DeviceName;
        }
        else
        {
            DeviceName = "No Device";
        }
    }
}
