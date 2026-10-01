# Button class

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Base class:** `Avalonia.Controls.Button`  
**Declaration:** `public class Button : Avalonia.Controls.Button`

The Kit's button adds themed variants, sizing, icons, elevation, optional activation feedback, and
loading protection. It retains Avalonia's command and routed-click model.

## Constructor and activation

```csharp
using AvaloniaControls.Kit.Controls;
using KitButton = AvaloniaControls.Kit.Controls.Button;

var button = new KitButton
{
    Content = "Save changes",
    Variant = ButtonVariant.Filled,
    Size = ControlSize.Medium,
    Shape = ButtonShape.Pill,
    Elevation = 1,
    IsRippleEnabled = true,
};

button.Click += (_, _) => System.Diagnostics.Debug.WriteLine("Save requested");
bool invoked = button.Invoke();
```

`Button()` has no parameters. Add the control to a parent to render it; `Invoke()` can request
activation without synthesizing a pointer event. An unparented control has no rendered ripple.

| Member | Result |
| --- | --- |
| `bool CanInvoke` | Computes effective enabled state, loading state, and command availability. |
| `bool Invoke()` | Returns false when activation is unavailable; otherwise runs the normal click/command path. |

`CanInvoke` is a computed CLR property, not a separately notifying Avalonia property. `Invoke()` does
not wait for an asynchronous command to finish; true means activation was allowed, not that saving succeeded.

## Kit properties

These are styled properties with corresponding static identifiers, for example `VariantProperty`
and `IsLoadingProperty`.

| Property | Type | Default | Purpose |
| --- | --- | --- | --- |
| `Variant` | `ButtonVariant` | `Filled` | Filled, Tonal, Outlined, Text, Danger, or DangerOutlined. |
| `Size` | `ControlSize` | `Medium` | Small, Medium, or Large sizing. |
| `Shape` | `ButtonShape` | `Rounded` | Rounded, Pill, or Square corners. |
| `Icon` / `IconTemplate` | `object?` / `IDataTemplate?` | null | Leading/trailing content and its renderer. |
| `IconPlacement` | `IconPlacement` | `Left` | Left or Right of the label. |
| `IsLoading` | `bool` | false | Loading presentation; suppresses click and command activation. |
| `IsFullWidth` | `bool` | false | Stretches horizontally within the parent's layout. |
| `Elevation` | `int` | 0 | Shadow depth, clamped to 0–4. |
| `IsRippleEnabled` | `bool` | false | Requests an activation ripple. |
| `IsAnimationEnabled` | `bool` | true | Enables surface transitions and ripples. |
| `RippleBrush` | `IBrush?` | null | Custom ripple brush; the template falls back to foreground. |
| `LoadingContent` / `LoadingContentTemplate` | `object?` / `IDataTemplate?` | null | Replaces the default spinner while preserving activation protection. |

Defaults above describe the Kit properties, not every inherited theme value. Layout still depends
on the parent, and touch input preserves the minimum interactive target even for small sizing.

## Inherited members you will commonly use

`Content`, `ContentTemplate`, `Command`, `CommandParameter`, `Click`, `ClickMode`, `IsDefault`,
`IsCancel`, `IsEnabled`, `Padding`, `Margin`, `Foreground`, `Background`, and alignment come from
Avalonia. Kit does not introduce competing copies of these members.

Use either `Click` for view-owned interaction or `Command` for application actions. Wiring the same
save operation to both will run it twice. `IsLoading` is not itself a persistence or concurrency service;
protect long-running work in the command/service too.

## Data templates in C#

```csharp
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using KitButton = AvaloniaControls.Kit.Controls.Button;

var button = new KitButton
{
    Content = "Publish",
    Icon = "Ready",
    IconTemplate = new FuncDataTemplate<string>((value, _) =>
        new TextBlock { Text = value, FontWeight = Avalonia.Media.FontWeight.SemiBold }),
};
```

A `Control` assigned directly to a slot is already a visual instance; do not reuse it in multiple
buttons. A template should create a fresh control each time it builds.

## Inheritance and template contracts

The class is not sealed. Its inherited protected `OnClick()` hook can be overridden for a specialized
button; call the base implementation to retain normal activation behavior, and respect `CanInvoke`
before adding side effects. Kit does not add a separate `OnInvoked` hook.

The inherited Kit style key retains the default theme for a subclass. Replacing the control template
is a different extension route: the default activation ripple uses `PART_Ripple` of type
`AvaloniaControls.Kit.Primitives.RipplePresenter`. An override that omits it has no default ripple
presentation. This does not mean applications need to construct that presenter for ordinary use.

For visuals and live examples, see [Button component](/components/button). For shared appearance,
see [Control themes](/recipes/control-themes); for C# bindings, see [Code-first setup](/csharp/code-first).
