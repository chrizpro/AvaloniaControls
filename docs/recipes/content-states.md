# Loading, empty, error, and refresh states

**Goal:** show a skeleton for an initial load, a helpful empty state when there is no report, and a
busy overlay while refreshing a report that is already visible. A failed refresh should not discard
useful existing content.

## Separate initial loading from refreshing

```xml
<StackPanel Spacing="16">
  <kit:Alert Severity="Error" Title="Report unavailable"
             Content="{Binding Error}" IsVisible="{Binding HasError}" />

  <kit:Card Title="Latest report" IsLoading="{Binding IsLoading}"
            IsBusy="{Binding IsRefreshing}" BusyContent="Refreshing…"
            Content="{Binding CurrentReport}">
    <kit:Card.ContentTemplate>
      <DataTemplate DataType="models:Report">
        <TextBlock Text="{Binding Summary}" TextWrapping="Wrap" />
      </DataTemplate>
    </kit:Card.ContentTemplate>
    <kit:Card.EmptyContent>
      <kit:EmptyState Title="No report yet"
                      Description="Refresh after your first activity is recorded." />
    </kit:Card.EmptyContent>
  </kit:Card>

  <kit:Button Content="Refresh" Command="{Binding RefreshCommand}" />
</StackPanel>
```

`Card.EmptyContent` is selected when its body content is null and it is not loading. An empty
collection is not null: for collection screens, derive an explicit empty flag or use the relevant
list control's empty-state API.

## Keep the previous result until a new one arrives

```csharp
using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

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
```

Start the initial load from your application's view activation/lifecycle, not from a constructor
that launches an unobserved task. Invoke `RefreshCommand.ExecuteAsync(null)` from an awaited UI
lifecycle handler. UI-bound state should be updated on the UI thread.

This example allows one command execution at a time. Add cancellation in the application service
when navigating away, and distinguish expected cancellation from a user-visible failure. If you
allow overlapping loads, also guard against an older response replacing a newer one.

## Check all four outcomes

Test a slow first result, a null result, a failed first load, and a failed refresh after success.
The final case should retain the old report while showing the error. Do not use an indeterminate
spinner for a known percentage; choose [Linear progress](/components/linear-progress) or a
determinate [Progress ring](/components/progress-ring) instead.

Related: [Card](/components/card), [Empty state](/components/empty-state), [Alert](/components/alert).
