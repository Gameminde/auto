// File: AutoDiagPro.UI/ViewModels/DtcViewModel.cs

namespace AutoDiagPro.UI.ViewModels;

using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using AutoDiagPro.Core.Interfaces;
using AutoDiagPro.Core.Entities;

/// <summary>
/// ViewModel for DTC reading and management.
/// </summary>
public partial class DtcViewModel : ViewModelBase
{
    private readonly IDiagnosticService _diagnosticService;
    private bool _isConnected;

    /// <summary>
    /// Gets the collection of DTCs.
    /// </summary>
    public ObservableCollection<DtcRecord> Dtcs { get; } = new();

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
                ReadDtcsCommand.NotifyCanExecuteChanged();
                ClearDtcsCommand.NotifyCanExecuteChanged();
            }
        }
    }

    /// <summary>
    /// Gets the total DTC count.
    /// </summary>
    public int DtcCount => Dtcs.Count;

    /// <summary>
    /// Initializes a new instance of the DtcViewModel.
    /// </summary>
    public DtcViewModel(IDiagnosticService diagnosticService)
    {
        _diagnosticService = diagnosticService;
        _diagnosticService.ConnectionStateChanged += OnConnectionStateChanged;
        _diagnosticService.DtcReceived += OnDtcReceived;
    }

    /// <summary>
    /// Read DTCs from the vehicle.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanReadDtcs))]
    private async Task ReadDtcsAsync()
    {
        await ExecuteBusyAsync(async () =>
        {
            StatusMessage = "Reading DTCs...";
            Dtcs.Clear();

            var dtcs = await _diagnosticService.ReadAllDtcsAsync();

            foreach (var dtc in dtcs)
            {
                Dtcs.Add(dtc);
            }

            OnPropertyChanged(nameof(DtcCount));
            StatusMessage = $"Found {Dtcs.Count} DTC(s)";
        }, "Reading DTCs...");
    }

    private bool CanReadDtcs() => IsConnected && !IsBusy;

    /// <summary>
    /// Clear DTCs from the vehicle.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanClearDtcs))]
    private async Task ClearDtcsAsync()
    {
        await ExecuteBusyAsync(async () =>
        {
            StatusMessage = "Clearing DTCs...";

            var success = await _diagnosticService.ClearDtcsAsync();

            if (success)
            {
                Dtcs.Clear();
                OnPropertyChanged(nameof(DtcCount));
                StatusMessage = "DTCs cleared successfully";
            }
            else
            {
                StatusMessage = "Failed to clear DTCs";
            }
        }, "Clearing DTCs...");
    }

    private bool CanClearDtcs() => IsConnected && !IsBusy && Dtcs.Count > 0;

    private void OnConnectionStateChanged(object? sender, Core.Events.ConnectionStateChangedEventArgs e)
    {
        IsConnected = e.IsConnected;
        
        if (!e.IsConnected)
        {
            Dtcs.Clear();
            OnPropertyChanged(nameof(DtcCount));
        }
    }

    private void OnDtcReceived(object? sender, Core.Events.DTCReceivedEventArgs e)
    {
        // DTCs are added via ReadAllDtcsAsync, this is for real-time notifications
    }
}
