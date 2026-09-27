# Pull to refresh

`PullToRefresh` tracks a downward touch gesture and runs `RefreshCommand` after `Threshold` is
crossed. Keep `IsRefreshing` true until the asynchronous refresh completes.

<Example example="pull-to-refresh" poster="/snapshots/pull-to-refresh-light.png" posterDark="/snapshots/pull-to-refresh-dark.png" :height="560" phoneOnly />

```xml
<kit:PullToRefresh RefreshCommand="{Binding RefreshCommand}">…</kit:PullToRefresh>
```
