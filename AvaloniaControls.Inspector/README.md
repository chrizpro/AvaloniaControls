# Avalonia Inspector

A separate, in-process desktop extension for Avalonia 11.3.20 and .NET 10,
inspired by the control and state workflow in Vue DevTools.

Build a local package from the repository root with
`dotnet pack AvaloniaControls.Inspector -c Release -o artifacts/nuget/inspector`.
Add that directory as a NuGet source for your desktop project and reference
`AvaloniaControls.Inspector` in Debug builds. You can also reference the
inspector project directly from the same checkout.

```csharp
using AvaloniaControls.Inspector;

// In your desktop Program.BuildAvaloniaApp():
var builder = AppBuilder.Configure<App>().UsePlatformDetect();
#if DEBUG
builder = builder.UseInspector();
#endif
return builder;
```

Press **Ctrl+Shift+F12** in the main window. For secondary windows use
`window.AttachInspector()` or `window.OpenInspector()`. An attachment is
idempotent and disposable; closing the target window detaches it automatically.

Browse logical or visual trees, filter by type or name, pick a control in the
running app, and inspect its properties, bounds, classes, and DataContext.
Filter properties by name, value, declaring owner, or source priority. The
inspector distinguishes effective values from styles, templates, inheritance,
local values, animation, and defaults. It indicates when a live edit overrides
the current value at the same priority.
Select a scalar property to edit it. Undo restores its previous value using
`SetCurrentValue`, preserving its binding or style source. A subsequent binding
update can overwrite your edit. Edits run real application property callbacks.

The Event Timeline records property changes, DataContext notifications, and
click, pointer press, key-down, and focus events routed through the target
window. Select an entry to see a read-only snapshot of scalar values on the
control that was selected at capture time and its DataContext. Routed entries
show the event source and handled status observed at the window. **Back to Live**
returns to editing. The timeline keeps at most 300 entries.
Select a writable scalar in the DataContext tab, enter a value, and press Enter
or click Apply. The view-model setter runs, and Undo restores the previous value.
DataContext inspection is shallow, with getters and setters executing in the
target process. Refresh the tree after navigating or adding controls. The picker
inspects the attached window; separate popup windows need their own attachment.

Select a property or DataContext value and click **Pin** to keep it in the
**Pinned** tab while inspecting other controls. Changes show the previous and
current values in the timeline. Its snapshots also retain the pinned values.
Use **Unpin Selected** to stop watching a value.

Turn on **Layout Overlay** to see blue bounds, amber margin, and green padding
on the selected control. Select a property to see its effective source, then
expand **Value sources** for active and inactive style setters when the Avalonia
runtime provides frame details.

## Live inspection through MCP

Opt in on the desktop debug build with
`builder.UseInspector(new InspectorOptions { EnableMcp = true })`.
The AvaloniaControls demo also accepts `AVALONIA_INSPECTOR_MCP=1` at launch
in Debug. Keep the MCP server and desktop app under the same local user.

Call `inspect_live_avalonia_control` in AvaloniaUI.MCP with the desktop
process ID and an exact selector such as `#SaveButton`. The result includes
local and effective enabled/visible states, visual ancestors, property sources,
and XAML or C# locations when available. Pass `property: "Text"` to inspect
a specific Avalonia property and its binding. When the runtime exposes binding
diagnostics, the response includes the expression, error category, failing
path segment, and fallback status when it can be verified. Repeat the same
inspection after reproducing the issue or applying a fix.

A process exposes one opted-in Inspector window. The endpoint closes when the
attachment is disposed or the window closes. Selectors are scoped to realized visual elements. When a
selector is ambiguous, reuse it with a returned visual path while the same
view is on screen. The endpoint reads runtime state and never invokes
commands, changes properties, or sends input. It returns scalar values only
for numbers, booleans, and enums, and skips direct property values.

### Trace one reproduction

1. Call `start_live_avalonia_trace` with the app PID and control selector.
   Optionally pass a property to watch, in addition to enabled state,
   visibility, and other common control properties.
2. Reproduce the issue in the running app.
3. Call `read_live_avalonia_trace` with the PID, returned trace ID, and
   `stop: true`. Follow `nextSequence` while `hasMore` is true.
   A `gap` indicates that older entries rolled off the buffer.

A trace records input as observed at the attached window, including source,
whether it reached the target subtree, and handled state at tunnel and
bubble phases when those phases are present. A pointer event within the
target's bounds can show a sibling overlay as its source. The visual ancestry
helps identify that source. Window observations do not identify the exact
handler that changed the event's handled state. Binding transitions are
sampled at observed input boundaries, periodically, and when the trace is
read, so very brief transitions can be missed. The trace omits key values,
typed text, and raw application objects.

Each attached window supports one trace at a time. The default duration is
30 seconds, configurable from 5 to 120 seconds. Recording stops
automatically if the target detaches. The current and three preceding
recordings remain readable until the Inspector detaches.

## Diagnostics workbench

Open **Diagnostics** after selecting a control. **Start capture** records
input, property and binding changes, navigation, and participating HTTP
requests. Select **Becomes disabled** or **Binding error** to capture the
next matching transition with surrounding evidence and available source
frames. Supply a property name to scope a binding-error condition. By
default the condition stops the recording. Hosts can opt into breaking in
an attached debugger with `InspectorOptions.PauseDebuggerOnBreakpoint`.

**Export** shows copyable JSON with final state, events, and drop counts.
**Compare** shows final value changes, changed event counts, and the first
difference in event order. Matching input IDs and HTTP request IDs identify
the boundaries of one input or request. For a link across subsystems, the
trace reports the app's ambient `System.Diagnostics.Activity` ID when
available. Chronological order alone is not evidence of causation.

**Inspect bindings** shows the path, metadata for the source and converter,
and validation and fallback observations exposed by Avalonia. **Find
resource** checks the selected control's lookup chain and shows the candidate
dictionary, theme branch, and packaged URI where available. Opaque providers
are marked as partial evidence. Resource discovery inspects the stored
entries without building deferred resources. A decoded image may expose
its value without its original asset URI.

**Hit-test center** tests the runtime input hit and reports the selected
control's bounds, desired size, z-index, and ancestor clip flags. MCP can
also test an explicit point in the top-level client area. Use an input
trace to see a pointer's observed capture owner. **App context** shows
observed binding edges and sections from opt-in `IInspectorContextProvider`
implementations. The demo provider adds the current route and, within
a Kit navigation stack, its current page and stack.

The MCP equivalents are `explain_live_avalonia_control`,
`read_live_avalonia_activity`, and `analyze_live_avalonia_traces`.
Use `compare_avalonia_trace_exports` to compare saved JSON after restarting
or rebuilding the app.

### Inspect a browser build

Run the WASM demo in Debug on a loopback URL with `?inspector=1`.
The page exposes `avaloniaInspector.request({ operation: "context",
selector: "MainView" })` in its browser console. Use `operation: "activity"`
to read recent browser startup and history navigation outcomes. For MCP,
start a dedicated local Chromium browser with a loopback DevTools port,
then pass its port, the exact tab URL, and the request to
`inspect_browser_avalonia`. The browser bridge is enabled in Debug.

## Navigation, network, and inventory

The timeline shows Kit `NavigationStack` outcomes, including completed
navigation, guard rejection, cancellation, and back attempts at the root.
The AvaloniaControls demo also reports route matches and fallbacks.
Applications with other routers can report their own outcomes through
`NavigationDiagnostics.Report` from AvaloniaControls.Kit. An active MCP trace
includes those navigation entries and opted-in HTTP activity from its window.

To configure HTTP mocks in a desktop debug build, give the Inspector and
your test clients the same fixture store:

```csharp
var fixtures = new InspectorHttpMocks();
builder.UseInspector(new InspectorOptions { HttpMocks = fixtures });
var client = new HttpClient(fixtures.CreateHandler());
```

You can also pass your existing inner handler to `CreateHandler`. In the
Inspector, open **Network** > **Mocks**, paste a JSON array, and click
**Apply rules**:

```json
[
  {
    "method": "GET",
    "url": "https://example.test/items",
    "status": 503,
    "body": { "message": "Try again later" }
  }
]
```

Fixtures also support `delayMs`, `timeout: true`, and a `sequence`:

```json
[{"url":"https://example.test/items","sequence":[{"status":503},{"timeout":true,"delayMs":250},{"status":200,"body":{"items":[]}}]}]
```

Each matching request consumes one step, then repeats the final step.
Applying rules resets the sequences.

Matching uses the method and the full URL including its query string.
Unmatched requests go to the inner handler. An invalid editor submission
keeps the previously applied rules. **Remove mocks** clears the active
fixtures. Only participating clients appear in the timeline. The timeline
shows method, URL without its query, outcome, status, and elapsed time.
**Network** > **Requests** shows pending requests as they arrive and
updates each row with the result. Filter by endpoint or HTTP method.

**Active** and **Inactive** filter realized controls by attachment and
effective visibility. **Not in view** lists public concrete control
types from the app and configured assemblies that are absent from the
realized visual tree. Refresh the tree after switching views. **Assets**
lists packaged `avares://` URIs with search and a selectable URI. Filter
by a common extension present in the inventory, or choose **Other** for
uncommon extensions and files without one.
`InspectorOptions.ComponentAssemblies` adds assemblies to both inventories.

## Handlers and commands

Select a control and open **Handlers & commands** to see its instance
routed-event subscriptions and registered command properties. Handler rows
show the method, event phases, and whether the subscription receives already
handled events. Use **Open handler source** for the method's source in Rider
when local portable PDBs are available. **Refresh wiring** picks up handlers
added or removed after selection. Command rows show binding and effective
command metadata. The view and the MCP `wiring` result are read-only.
The wired handler list covers instance subscriptions exposed by the Avalonia
runtime. Use an input trace alongside it to see what happened during a
reproduction.

## Navigate to source

Right-click a tree node and choose **Go to control class**, **Go to XAML declaration**,
or **Go to DataContext class**. Right-click selects the clicked node before opening
the menu. The XAML action uses Avalonia's recorded file, line, and column, including
unnamed controls and repeated instances of the same type. Enable
`<AvaloniaXamlCreateSourceInfo>true</AvaloniaXamlCreateSourceInfo>` in the project
containing the XAML if needed; Avalonia 11.3.20 defaults to enabling it in Debug.

Class navigation reads matching sidecar or embedded portable PDBs and opens a
local source document. It prefers a recognizable type declaration before the first
sequence point, falling back to that executable statement. It does not search by
class filename, download external sources, or decompile framework assemblies.
Missing metadata, source files, and editor failures appear in the status bar.

Running Rider is detected automatically. Otherwise put its executable on PATH or
configure an executable explicitly (use `rider64.exe`, not the Windows `.cmd` wrapper):

```csharp
builder.UseInspector(new InspectorOptions
{
    RiderExecutablePath = @"C:\Tools\Rider\bin\rider64.exe",
    // Optional, for a moved checkout:
    ResolveSourcePath = path => path.Replace(@"C:\old-checkout", @"D:\work\app")
});
```

`InspectorOptions.OpenSource` can supply another editor integration as an
`Action<SourceLocation>`. The same options can be passed to `AttachInspector` or
`OpenInspector`; the first attachment's options remain in effect until disposed.
The default launcher passes file, line, and column as individual process arguments.

The inspector supports local desktop attachment and records routed events
observed at the attached window. CPU and memory profiling belong in an external profiler.
It uses Avalonia public APIs and does not depend on Avalonia's developer-tools
package. It is an independent project with no Avalonia affiliation.

No data is uploaded. Keep the project reference and initialization Debug-only
when you do not want inspection available in a shipped application. The project
currently inherits this repository's MIT license; pricing, commercial licensing,
and any donation arrangement have not been implemented or announced.
