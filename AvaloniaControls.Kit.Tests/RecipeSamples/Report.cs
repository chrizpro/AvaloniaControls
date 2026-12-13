using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaControls.Kit.Tests.RecipeSamples;

public sealed record Report(string Summary);

public sealed class ReportViewModel : ObservableObject
{
    private readonly Func<Task<Report?>> _load;
    private Report? _currentReport;
    private bool _isLoading;
    private bool _isRefreshing;
    private string? _error;

    public Report? CurrentReport
    {
        get => _currentReport;
        private set => SetProperty(ref _currentReport, value);
    }
    public bool IsLoading
    {
        get => _isLoading;
        private set => SetProperty(ref _isLoading, value);
    }
    public bool IsRefreshing
    {
        get => _isRefreshing;
        private set => SetProperty(ref _isRefreshing, value);
    }
    public string? Error
    {
        get => _error;
        private set
        {
            if (SetProperty(ref _error, value)) OnPropertyChanged(nameof(HasError));
        }
    }
    public bool HasError => Error is not null;
    public IAsyncRelayCommand RefreshCommand { get; }

    public ReportViewModel(Func<Task<Report?>> load)
    {
        _load = load;
        RefreshCommand = new AsyncRelayCommand(RefreshAsync);
    }

    private async Task RefreshAsync()
    {
        Error = null;
        IsLoading = CurrentReport is null;
        IsRefreshing = CurrentReport is not null;
        try { CurrentReport = await _load(); }
        catch (Exception) { Error = "Could not load the report. Try refreshing."; }
        finally { IsLoading = false; IsRefreshing = false; }
    }
}
