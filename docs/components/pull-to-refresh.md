# Pull to refresh

`PullToRefresh` tracks a downward touch gesture and runs `RefreshCommand` after `Threshold` is
crossed. Keep `IsRefreshing` true until the asynchronous refresh completes.

<Example example="pull-to-refresh" poster="/snapshots/pull-to-refresh-light.png" posterDark="/snapshots/pull-to-refresh-dark.png" :height="560" phoneOnly />

```xml
<kit:PullToRefresh RefreshCommand="{Binding RefreshCommand}">…</kit:PullToRefresh>
```

`RequestRefresh()` checks the command and begins the same busy state as the gesture.
`CompleteRefresh()` ends it. `RefreshCommandParameter`, `RefreshRequested`, `RefreshCompleted`, and
their protected hooks make asynchronous orchestration explicit without requiring a gesture.
