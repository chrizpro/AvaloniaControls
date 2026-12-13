# Pull to Refresh

## Overview

`PullToRefresh` tracks a downward touch gesture and runs `RefreshCommand` after `Threshold` is
crossed. Keep `IsRefreshing` true until the asynchronous refresh completes.

## Examples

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

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Content` | `object?` | `null` | Inherited from ContentControl. |
| `IsRefreshing` | `bool` | `false` | Two-way flag indicating that refresh work is running. |
| `PullProgress` | `double` | `0` | Read-only pull distance as a fraction of Threshold, clamped to 0–1. |
| `RefreshCommand` | `ICommand?` | `null` | Command executed after a refresh request commits. |
| `RefreshCommandParameter` | `object?` | `null` | Value passed to RefreshCommand. |
| `Threshold` | `double` | `72` | Downward distance in device-independent pixels required to request refresh. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `CompleteRefresh()` | `bool` | Ends an active refresh and raises RefreshCompleted. Returns false when no refresh is running. |
| `RequestRefresh()` | `bool` | Starts refresh, raises RefreshRequested, and executes the command when allowed. Returns false while already refreshing or when the command cannot execute. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `RefreshRequested` | `EventArgs` | Raised when RequestRefresh starts refresh work. |
| `RefreshCompleted` | `EventArgs` | Raised when IsRefreshing changes from true to false. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|PulltoRefresh`. Entries written as `PulltoRefresh:state` are selector forms: append the pseudo-class to the type selector, such as `kit|PulltoRefresh:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `PullToRefresh` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBrushForegroundMuted` | Foreground Muted brush from the active theme. |
| `PullToRefresh:pulling` | State selector maintained by the control; use it in styles to customize that state. |
| `PullToRefresh:refreshing` | State selector maintained by the control; use it in styles to customize that state. |
