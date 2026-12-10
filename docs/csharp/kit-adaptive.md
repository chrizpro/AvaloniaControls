# KitAdaptive Class

Provides attached properties and helpers that configure inherited adaptive overrides without XAML, or
report which values a control currently resolves.

**Namespace:** `AvaloniaControls.Kit.Adaptive`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [KitAdaptive](/csharp/kit-adaptive)

```csharp
public static class KitAdaptive
```

## Remarks

An override changes adaptive behavior, not the actual window size or your application's layout. Widths
at a boundary belong to the smaller category.

`CompactMaxWidth` and `MediumMaxWidth` are static. Configure them at application startup; changing them
is not itself a notification that refreshes existing controls.

`FormFactor` has the values `Compact`, `Medium` and `Expanded`. `InputMode` has `Pointer` and `Touch`.

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Adaptive;

var root = new StackPanel();
KitAdaptive.SetFormFactor(root, FormFactor.Compact);
KitAdaptive.SetInputMode(root, InputMode.Touch);

// Descendants inherit the overrides.
var effective = KitAdaptive.ResolveFormFactor(root);

// Return this subtree to automatic detection.
KitAdaptive.SetFormFactor(root, null);
KitAdaptive.SetInputMode(root, null);
```

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `FormFactorProperty` | `AttachedProperty<FormFactor?>` | Identifies the `FormFactor` attached property. It is inherited by descendants. |
| `InputModeProperty` | `AttachedProperty<InputMode?>` | Identifies the `InputMode` attached property. It is inherited by descendants. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CompactMaxWidth` | `double` | Gets or sets the widest window that counts as `Compact`. The default is 600. |
| `MediumMaxWidth` | `double` | Gets or sets the widest window that counts as `Medium`. The default is 1024. |

## Methods

| Name | Description |
| --- | --- |
| `FromWidth(double)` | Classifies a width as a `FormFactor` using the configured breakpoints. |
| `GetFormFactor(StyledElement)` | Gets the nullable width-category override on an element. |
| `GetInputMode(StyledElement)` | Gets the nullable input-mode override on an element. |
| `ResolveFormFactor(StyledElement)` | Returns the override, or classifies the containing window's width. Without a usable window, returns `Expanded`. |
| `ResolveInputMode(StyledElement)` | Returns the override, or the input mode detected for the containing window. |
| `SetFormFactor(StyledElement, FormFactor?)` | Sets the width-category override on an element. Pass `null` to return to automatic detection. |
| `SetInputMode(StyledElement, InputMode?)` | Sets the input-mode override on an element. Pass `null` to return to automatic detection. |

## See also

- [Adaptive axis](/guide/adaptive)
- [Touch-friendly layout](/recipes/touch-layout)
- [Class index](/csharp/classes)
