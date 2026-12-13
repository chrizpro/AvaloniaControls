# Desktop inspector

`AvaloniaControls.Inspector` is a separate desktop extension inspired by Vue
DevTools: browse the running control hierarchy alongside its properties and
DataContext, then watch changes while interacting with the application.
It works with ordinary Avalonia controls as well as Kit controls.

## Try it in the playground

```sh
dotnet run --project AvaloniaControls.Desktop -c Debug
```

Press **Ctrl+Shift+F12** in the playground window. The inspector opens in its own
window. This integration is Debug-only. The browser playground embedded in this
site does not load the desktop inspector.

## Add it to your app

Build a local NuGet package from this repository:

```sh
dotnet pack AvaloniaControls.Inspector -c Release -o artifacts/nuget/inspector
```

Add the output directory as a NuGet source, then add the package to your desktop head:

```xml
<ItemGroup Condition="'$(Configuration)' == 'Debug'">
  <PackageReference Include="AvaloniaControls.Inspector" Version="0.1.7" />
</ItemGroup>
```

For a project in the same checkout, you can use a project reference instead:

```xml
<ItemGroup Condition="'$(Configuration)' == 'Debug'">
  <ProjectReference Include="../AvaloniaControls.Inspector/AvaloniaControls.Inspector.csproj" />
</ItemGroup>
```

Enable it after configuring your desktop application:

```csharp
#if DEBUG
using AvaloniaControls.Inspector;
#endif

public static AppBuilder BuildAvaloniaApp()
{
    var builder = AppBuilder.Configure<App>().UsePlatformDetect();
#if DEBUG
    builder = builder.UseInspector();
#endif
    return builder;
}
```

The host remains responsible for its application theme. The inspector supplies
its own Fluent theme. The extension targets .NET 10 and Avalonia 11.3.20, matching
the repository. For a secondary window, call `window.AttachInspector()` once on
the UI thread. `window.OpenInspector()` opens it immediately. Dispose the
attachment to disable the shortcut and close its inspector.

## Inspect a running control

1. Choose **Logical** for the application hierarchy or **Visual** to include
   template parts. Search by control type or name; matching ancestor paths remain.
2. Select a tree node or enable **Pick control** and click in the application.
   The blue outline locates the selected control. Escape cancels picking.
3. Read the properties, bounds, classes, and DataContext type. Search the details
   by property or value. Each Avalonia property shows its declaring owner and
   effective value's priority. The **DataContext** tab shows public, non-indexed
   properties as shallow values, with edits available for scalar properties
   with public setters.
4. Select an editable property, enter a value, and press Enter or choose **Apply**. Choose
   **Undo** to restore the previous value. Numbers use invariant culture; enum
   values use their names; `null` clears nullable values and strings.
5. Select an entry in the **Event Timeline** to inspect the scalar properties and
   DataContext values captured at that moment. **Back to Live** returns to
   editing. **Pause recording** stops new entries, and **Clear** removes recorded
   entries. The tree follows navigation and new controls on its own.
6. Use **Pin** on a property or DataContext row to watch the value across
   selections. The **Pinned** tab shows live watches, and pinned changes show
   their previous and current values in the timeline. A pinned DataContext value
   follows the instance selected when you pinned it.
7. Enable **Layout Overlay** for blue bounds, amber margin, and green padding.
   Select a property and expand **Value sources** to inspect available style
   selectors and see which setter is currently effective.

## Navigate to code

Right-click a tree node to select it and open its context menu:

- **Go to control class** opens the C# source for the control's runtime type.
- **Go to XAML declaration** opens the file, line, and column recorded for that
  specific instance. Repeated controls of the same type are handled individually.
- **Go to DataContext class** opens the C# source for its current DataContext type.

The default editor is Rider. Start Rider before navigating, add its executable's
directory to PATH, or configure the executable:

```csharp
builder = builder.UseInspector(new InspectorOptions
{
    RiderExecutablePath = @"C:\Tools\Rider\bin\rider64.exe"
});
```

Use the Windows executable rather than a `.cmd` wrapper. On Linux or macOS a
Rider executable or Unix launcher on PATH is supported. Rider receives the file,
line, and column through its documented
[command-line navigation arguments](https://www.jetbrains.com/help/rider/Opening_Files_from_Command_Line.html).

XAML navigation uses
[Avalonia's source metadata](https://docs.avaloniaui.net/api/avalonia/markup/xaml/diagnostics/xamlsourceinfo).
Avalonia 11.3.20 enables it in Debug builds. To enable it explicitly, add this to
the project containing the XAML and rebuild:

```xml
<PropertyGroup>
  <AvaloniaXamlCreateSourceInfo>true</AvaloniaXamlCreateSourceInfo>
</PropertyGroup>
```

C# navigation requires a matching portable PDB next to the assembly, or embedded
symbols (`DebugType=embedded`), and a local source file. It prefers a recognizable
type declaration in the PDB's source document; otherwise it opens a source
statement belonging to that type. Classes with no executable sequence points and
framework classes without local source report that navigation is unavailable.
External library sources are not downloaded or decompiled. Code-created controls
do not have XAML declarations.

If the checkout moved, map recorded source paths to their new locations:

```csharp
builder = builder.UseInspector(new InspectorOptions
{
    ResolveSourcePath = path => path.Replace(@"C:\old-checkout", @"D:\work\app")
});
```

For another editor, set `InspectorOptions.OpenSource` to an `Action<SourceLocation>`.
Options also work with `window.AttachInspector(options)` and
`window.OpenInspector(options)`. The first attachment's options are used until
that attachment is disposed. Missing source files, missing metadata, and editor
launch failures are reported in the inspector's status bar.

## Behavior and limits

Edits apply immediately inside your process. `SetCurrentValue` keeps existing
bindings and style sources, so later binding updates can replace an edit. Undo
restores the preceding value rather than rewinding application state. Supported
edits include strings, booleans, named enum values, and common numeric types;
object-valued and read-only properties remain view-only.
DataContext edits call the public view-model setter. Bindings refresh when
the view model publishes the usual property-change notifications.

The timeline observes the selected control's Avalonia properties, its current
`INotifyPropertyChanged` DataContext, and routed click, pointer press, key-down,
and focus events that reach the target window. Routed entries show the source
and handled status as observed at the window. The timeline keeps 300 entries
across selections. Each snapshot contains up to 128 scalar control properties
and 64 scalar DataContext properties. Choosing a snapshot leaves the application
running. Notifications from a replaced DataContext are detached. Closing the
inspector releases subscriptions, highlighting, and undo references.

State inspection calls application getters. Values are truncated to 500
characters, getter exceptions appear inline, and nested objects are not traversed.
This version does not attach to other processes, inspect binding expressions,
profile styles/resources, or trace every application event. Picking is limited
to the attached window rather than separate popup windows.

The logical and visual views follow Avalonia's
[two control trees](https://docs.avaloniaui.net/docs/fundamentals/visual-and-logical-trees).
This is an independent extension, with no affiliation or commercial arrangement
with Avalonia. The code currently follows the repository's MIT license; no
purchase plan or donation policy is announced.
