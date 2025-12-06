// File: AutoDiagPro.UI/ViewModels/ViewModelBase.cs

namespace AutoDiagPro.UI.ViewModels;

using CommunityToolkit.Mvvm.ComponentModel;

/// <summary>
/// Base class for all ViewModels.
/// Provides INotifyPropertyChanged via CommunityToolkit.Mvvm.
/// </summary>
public abstract class ViewModelBase : ObservableObject
{
    private bool _isBusy;
    private string? _statusMessage;

    /// <summary>
    /// Gets or sets whether the ViewModel is busy.
    /// </summary>
    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    /// <summary>
    /// Gets or sets the status message.
    /// </summary>
    public string? StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    /// <summary>
    /// Execute an action while showing busy state.
    /// </summary>
    protected async Task ExecuteBusyAsync(Func<Task> action, string? message = null)
    {
        try
        {
            IsBusy = true;
            StatusMessage = message;
            await action();
        }
        finally
        {
            IsBusy = false;
            StatusMessage = null;
        }
    }
}
