# Pull to refresh

`PullToRefresh` tracks a downward touch gesture and runs `RefreshCommand` after `Threshold` is
crossed. Keep `IsRefreshing` true until the asynchronous refresh completes.

<Example example="pull-to-refresh" poster="/snapshots/fig-pull-to-refresh-light.png" posterDark="/snapshots/fig-pull-to-refresh-dark.png" :height="560" phoneOnly />

```xml
<kit:PullToRefresh RefreshCommand="{Binding RefreshCommand}">…</kit:PullToRefresh>
```

`RequestRefresh()` checks the command and begins the same busy state as the gesture.
`CompleteRefresh()` ends it. `RefreshCommandParameter`, `RefreshRequested`, `RefreshCompleted`, and
their protected hooks make asynchronous orchestration explicit without requiring a gesture.

The figure shows the content at rest and while `IsRefreshing` is true: the indicator sits above the
content rather than over it, so the list stays readable while it updates.

```csharp
[RelayCommand]
private async Task RefreshAsync()
{
    await _inbox.SyncAsync();
    IsRefreshing = false;   // bound two-way to PullToRefresh.IsRefreshing
}
```
