// File: AutoDiagPro.UI/ViewModels/LiveDataViewModel.cs

namespace AutoDiagPro.UI.ViewModels;

using System.Collections.ObjectModel;
using System.Timers;
using CommunityToolkit.Mvvm.Input;
using AutoDiagPro.Core.Interfaces;

/// <summary>
/// ViewModel for live data monitoring.
/// </summary>
public partial class LiveDataViewModel : ViewModelBase, IDisposable
{
    private readonly IDiagnosticService _diagnosticService;
    private readonly System.Timers.Timer _refreshTimer;
    private bool _isConnected;
    private bool _isMonitoring;
    private int _refreshRateMs = 500;
    private bool _disposed;

    /// <summary>
    /// Gets the collection of live data items.
    /// </summary>
    public ObservableCollection<LiveDataItem> LiveDataItems { get; } = new();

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
                StartMonitoringCommand.NotifyCanExecuteChanged();
                StopMonitoringCommand.NotifyCanExecuteChanged();
            }
        }
    }

    /// <summary>
    /// Gets or sets whether monitoring is active.
    /// </summary>
    public bool IsMonitoring
    {
        get => _isMonitoring;
        set
        {
            if (SetProperty(ref _isMonitoring, value))
            {
                StartMonitoringCommand.NotifyCanExecuteChanged();
                StopMonitoringCommand.NotifyCanExecuteChanged();
            }
        }
    }

    /// <summary>
    /// Gets or sets the refresh rate in milliseconds.
    /// </summary>
    public int RefreshRateMs
    {
        get => _refreshRateMs;
        set
        {
            if (SetProperty(ref _refreshRateMs, value))
            {
                _refreshTimer.Interval = value;
            }
        }
    }

    /// <summary>
    /// Initializes a new instance of the LiveDataViewModel.
    /// </summary>
    public LiveDataViewModel(IDiagnosticService diagnosticService)
    {
        _diagnosticService = diagnosticService;
        _diagnosticService.ConnectionStateChanged += OnConnectionStateChanged;

        _refreshTimer = new System.Timers.Timer(_refreshRateMs);
        _refreshTimer.Elapsed += OnRefreshTimerElapsed;

        // Add default PIDs (OBD-II)
        LiveDataItems.Add(new LiveDataItem(0x0C, "Engine RPM", "RPM"));
        LiveDataItems.Add(new LiveDataItem(0x0D, "Vehicle Speed", "km/h"));
        LiveDataItems.Add(new LiveDataItem(0x05, "Coolant Temp", "°C"));
        LiveDataItems.Add(new LiveDataItem(0x0F, "Intake Air Temp", "°C"));
        LiveDataItems.Add(new LiveDataItem(0x11, "Throttle Position", "%"));
        LiveDataItems.Add(new LiveDataItem(0x2F, "Fuel Level", "%"));
    }

    /// <summary>
    /// Start live data monitoring.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanStartMonitoring))]
    private void StartMonitoring()
    {
        IsMonitoring = true;
        _refreshTimer.Start();
        StatusMessage = "Monitoring live data...";
    }

    private bool CanStartMonitoring() => IsConnected && !IsMonitoring && !IsBusy;

    /// <summary>
    /// Stop live data monitoring.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanStopMonitoring))]
    private void StopMonitoring()
    {
        _refreshTimer.Stop();
        IsMonitoring = false;
        StatusMessage = "Monitoring stopped";
    }

    private bool CanStopMonitoring() => IsMonitoring;

    private async void OnRefreshTimerElapsed(object? sender, ElapsedEventArgs e)
    {
        if (!IsConnected || !IsMonitoring) return;

        try
        {
            var pids = LiveDataItems
                .Where(x => x.IsEnabled)
                .Select(x => x.Pid)
                .ToList();

            if (pids.Count == 0) return;

            var data = await _diagnosticService.ReadLiveDataAsync(pids);

            foreach (var item in LiveDataItems)
            {
                if (data.TryGetValue(item.Pid, out var value))
                {
                    item.UpdateValue(value);
                }
            }
        }
        catch
        {
            // Ignore errors during monitoring
        }
    }

    private void OnConnectionStateChanged(object? sender, Core.Events.ConnectionStateChangedEventArgs e)
    {
        IsConnected = e.IsConnected;

        if (!e.IsConnected && IsMonitoring)
        {
            StopMonitoring();
        }
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _refreshTimer.Stop();
            _refreshTimer.Dispose();
            _disposed = true;
        }
    }
}

/// <summary>
/// Represents a live data item.
/// </summary>
public class LiveDataItem : ViewModelBase
{
    private object? _value;
    private bool _isEnabled = true;

    /// <summary>
    /// Gets the PID.
    /// </summary>
    public ushort Pid { get; }

    /// <summary>
    /// Gets the name.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the unit.
    /// </summary>
    public string Unit { get; }

    /// <summary>
    /// Gets or sets the current value.
    /// </summary>
    public object? Value
    {
        get => _value;
        set => SetProperty(ref _value, value);
    }

    /// <summary>
    /// Gets the formatted value.
    /// </summary>
    public string FormattedValue => Value != null ? $"{Value} {Unit}" : "--";

    /// <summary>
    /// Gets or sets whether this item is enabled for monitoring.
    /// </summary>
    public bool IsEnabled
    {
        get => _isEnabled;
        set => SetProperty(ref _isEnabled, value);
    }

    /// <summary>
    /// Initializes a new instance of LiveDataItem.
    /// </summary>
    public LiveDataItem(ushort pid, string name, string unit)
    {
        Pid = pid;
        Name = name;
        Unit = unit;
    }

    /// <summary>
    /// Update the value.
    /// </summary>
    public void UpdateValue(object? value)
    {
        Value = value;
        OnPropertyChanged(nameof(FormattedValue));
    }
}
