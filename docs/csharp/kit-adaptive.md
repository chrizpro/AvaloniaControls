# KitAdaptive class

**Namespace:** `AvaloniaControls.Kit.Adaptive`  
**Declaration:** `public static class KitAdaptive`

Configure inherited adaptive overrides without XAML, or ask which values a control currently resolves.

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

| Member | Meaning |
| --- | --- |
| `GetFormFactor` / `SetFormFactor` | Read or set the nullable, inherited width-category override on a `StyledElement`. |
| `GetInputMode` / `SetInputMode` | Read or set the nullable, inherited input-mode override. |
| `ResolveFormFactor` | Return the override, or classify the containing window's width; without a usable window, return `Expanded`. |
| `ResolveInputMode` | Return the override, or the detected input mode for the containing window. |
| `FromWidth(double)` | Classify a width using the configured breakpoints. |

`FormFactor` has `Compact`, `Medium`, and `Expanded` values. `InputMode` has `Pointer` and `Touch`.
The attached-property identifiers are `FormFactorProperty` and `InputModeProperty`.

`CompactMaxWidth` defaults to 600 and `MediumMaxWidth` to 1024. Widths at a boundary belong to
the smaller category. Configure these static breakpoints at application startup; changing them is
not itself a notification that refreshes existing controls.

An override changes adaptive behavior, not the actual window size or your application's layout.
See [Adaptive axis](/guide/adaptive) and [Touch-friendly layout](/recipes/touch-layout).
