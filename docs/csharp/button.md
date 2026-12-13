# Button Class

Represents a themed button with variants, sizing, icons, elevation, optional activation feedback, and
loading protection. It retains Avalonia's command and routed-click model.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [Avalonia.Controls.Button](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Button) → [Button](/csharp/button)
**Derived:** `FloatingActionButton`

```csharp
public class Button : Avalonia.Controls.Button
```

## Remarks

Use either `Click` for view-owned interaction or `Command` for application actions. Wiring the same
save operation to both runs it twice. `IsLoading` suppresses click and command activation, but it is
not a persistence or concurrency service; protect long-running work in the command or service too.

Kit and Avalonia both define `Button`. Use a C# alias where both namespaces are imported.

## Examples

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

A template can render the icon. A `Control` assigned directly to a slot is already a visual instance,
so do not reuse it in several buttons; a template should create a fresh control each time it builds.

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

## Constructors

| Name | Description |
| --- | --- |
| `Button()` | Initializes a new instance of the `Button` class. Add it to a parent to render it; an unparented control has no rendered ripple. |

## Fields

Each styled property has a static `AvaloniaProperty` identifier for bindings and property-system calls.

| Name | Type | Description |
| --- | --- | --- |
| `VariantProperty` | `StyledProperty<ButtonVariant>` | Identifies the `Variant` property. |
| `SizeProperty` | `StyledProperty<ControlSize>` | Identifies the `Size` property. |
| `ShapeProperty` | `StyledProperty<ButtonShape>` | Identifies the `Shape` property. |
| `IconProperty` | `StyledProperty<object?>` | Identifies the `Icon` property. |
| `IconTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `IconTemplate` property. |
| `IconPlacementProperty` | `StyledProperty<IconPlacement>` | Identifies the `IconPlacement` property. |
| `IsLoadingProperty` | `StyledProperty<bool>` | Identifies the `IsLoading` property. |
| `IsFullWidthProperty` | `StyledProperty<bool>` | Identifies the `IsFullWidth` property. |
| `ElevationProperty` | `StyledProperty<int>` | Identifies the `Elevation` property. |
| `IsRippleEnabledProperty` | `StyledProperty<bool>` | Identifies the `IsRippleEnabled` property. |
| `IsAnimationEnabledProperty` | `StyledProperty<bool>` | Identifies the `IsAnimationEnabled` property. |
| `RippleBrushProperty` | `StyledProperty<IBrush?>` | Identifies the `RippleBrush` property. |
| `LoadingContentProperty` | `StyledProperty<object?>` | Identifies the `LoadingContent` property. |
| `LoadingContentTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `LoadingContentTemplate` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CanInvoke` | `bool` | Gets whether activation is currently possible: the control is effectively enabled, not loading, and its command (if any) can execute. Read-only and computed; it does not raise change notifications. |
| `Elevation` | `int` | Gets or sets the shadow depth, clamped to 0–4. The default is 0. |
| `Icon` | `object?` | Gets or sets the icon content. The default is `null`. |
| `IconPlacement` | `IconPlacement` | Gets or sets which side of the label the icon is on. The default is `Left`. |
| `IconTemplate` | `IDataTemplate?` | Gets or sets the template that renders `Icon`. The default is `null`. |
| `IsAnimationEnabled` | `bool` | Gets or sets whether surface transitions and ripples run. The default is `true`. |
| `IsFullWidth` | `bool` | Gets or sets whether the button stretches horizontally within its parent's layout. The default is `false`. |
| `IsLoading` | `bool` | Gets or sets whether the loading presentation is shown. While `true`, click and command activation are suppressed. The default is `false`. |
| `IsRippleEnabled` | `bool` | Gets or sets whether activation shows a ripple. The default is `false`. |
| `LoadingContent` | `object?` | Gets or sets the content that replaces the default spinner while loading. Activation protection is preserved. The default is `null`. |
| `LoadingContentTemplate` | `IDataTemplate?` | Gets or sets the template that renders `LoadingContent`. The default is `null`. |
| `RippleBrush` | `IBrush?` | Gets or sets the ripple brush. The default is `null`, and the template falls back to the foreground. |
| `Shape` | `ButtonShape` | Gets or sets the corner shape: `Rounded`, `Pill`, or `Square`. The default is `Rounded`. |
| `Size` | `ControlSize` | Gets or sets the size: `Small`, `Medium`, or `Large`. The default is `Medium`. Touch input keeps the minimum interactive target even at `Small`. |
| `Variant` | `ButtonVariant` | Gets or sets the emphasis: `Filled`, `Tonal`, `Outlined`, `Text`, `Danger`, or `DangerOutlined`. The default is `Filled`. |

## Methods

| Name | Description |
| --- | --- |
| `Invoke()` | Requests activation without synthesizing a pointer event. Returns `false` when `CanInvoke` is `false`; otherwise runs the normal click and command path and returns `true`. It does not wait for an asynchronous command, so `true` means activation was allowed, not that the work succeeded. |
| `protected override OnApplyTemplate(TemplateAppliedEventArgs)` | Locates the ripple presenter in the applied template. |
| `protected override OnClick()` | Does nothing while `IsLoading` is `true`; otherwise plays the ripple (when enabled), raises `Click` and runs the command. Override it in a subclass; call the base implementation to keep normal activation, and respect `CanInvoke` before adding side effects. |

The control also overrides the visual-tree attach and detach hooks, the pointer press, release and
capture-lost hooks, and `OnPropertyChanged` to keep its pseudo-classes and ripple current. There is no
separate `OnInvoked` hook.

## Events

`Button` declares no events of its own. It uses the inherited [`Click`](#inherited-members) event.

## Template parts

| Name | Type | Description |
| --- | --- | --- |
| `PART_Ripple` | `RipplePresenter` | Draws the activation ripple. A replacement control template that omits it has no ripple. Ordinary use does not need to construct it. |

A subclass keeps the default theme because it inherits the Kit style key.

## Inherited members

Members you will commonly use, all from Avalonia and not redeclared by Kit: `Content`,
`ContentTemplate`, `Command`, `CommandParameter`, `Click`, `ClickMode`, `IsDefault`, `IsCancel`,
`IsEnabled`, `Padding`, `Margin`, `Foreground`, `Background`, and the alignment properties.

## See also

- [Button component](/components/button): appearance and live examples
- [Class index](/csharp/classes)
- [Control themes](/recipes/control-themes)
- [Code-first setup](/csharp/code-first)
