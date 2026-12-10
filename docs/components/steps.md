# Steps

## Overview

A task in numbered steps — a checkout, an onboarding, a form too long for one screen — with the progress through them drawn as a row of markers above the current step's content.

## Examples

### Presentation and behavior options


<Example example="steps-options" poster="/snapshots/fig-steps-options-light.png" posterDark="/snapshots/fig-steps-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```csharp
steps.CanMoveTo = index => index != 1 || viewModel.IsDetailsValid;
// If validation state changes without changing the delegate:
steps.RefreshNavigation();
// Next(), Back(), their commands, and direct selection respect the policy.
steps.Next();
```

`RefreshNavigation()` recalculates `CanGoNext`, `CanGoBack`, and command availability. `OnCanMoveTo(int index)` is the corresponding protected virtual subclass hook.

`CanMoveTo` is a C# delegate evaluated for method/command requests and direct selection. Keep it pure: it can run when command availability is calculated. Override `OnCanMoveTo(index)` for reusable subclass validation, or assign a delegate for composition. Call `RefreshNavigation()` when external validation state changes. The existing linear-order rule remains in force; the policy cannot bypass an unreached step. `Reset()` also respects the policy if it changes selection.

A multi-stage task with progress markers and one current content page. To show progress without pages of content, use [Timeline](/components/timeline#as-a-stepper) as a stepper. `Steps` derives from
`TabControl`, but adds ordered progress, completion state and command-friendly movement.

```xml
<kit:Steps x:Name="Checkout" IsLinear="True">
  <kit:StepItem Header="Account" Description="Name and email"><views:AccountStep /></kit:StepItem>
  <kit:StepItem Header="Plan" Description="Seats and billing"><views:PlanStep /></kit:StepItem>
  <kit:StepItem Header="Payment" HasError="{Binding PaymentRejected}"><views:PaymentStep /></kit:StepItem>
</kit:Steps>

<kit:Button Content="Back" Command="{Binding #Checkout.BackCommand}" />
<kit:Button Content="Continue" Command="{Binding #Checkout.NextCommand}" />
```

<Example example="steps" poster="/snapshots/fig-steps-light.png" posterDark="/snapshots/fig-steps-dark.png" :height="520" caption="A linear wizard; Continue unlocks the next step and completed steps remain revisitable." />

With `IsLinear`, clicking ahead of `FurthestIndex` is refused, but users can revisit reached steps.
Call `Reset()` when the whole flow is restarted. Set `HasError` on a `StepItem` to make a rejected
stage discoverable.

### More options

The [Advanced controls guide](/guide/advanced-controls) covers the newer interaction, presentation and data options for this control, along with its known limits.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `BackCommand` | `ICommand` | `—` | Actions with automatic CanExecute updates. |
| `CanGoBack` | `bool` | `—` | Read-only movement state. |
| `CanGoNext` | `bool` | `—` | Read-only movement state. |
| `CanMoveTo` | `Func<int, bool>?` | `null` | Composable policy for Next, Back, and direct step selection. |
| `FurthestIndex` | `int` | `—` | Read-only furthest stage reached. |
| `IsLinear` | `bool` | `true` | Requires steps to be reached in order. |
| `ItemsSource` | `IEnumerable?` | `null` | Inherited from ItemsControl. |
| `ItemTemplate` | `IDataTemplate?` | `null` | Inherited from ItemsControl. |
| `NextCommand` | `ICommand` | `—` | Actions with automatic CanExecute updates. |
| `SelectedIndex` | `int` | `—` | Inherited from SelectingItemsControl. |
| `SelectedItem` | `object?` | `—` | Inherited from SelectingItemsControl. |
| `StepItem.Content` | `object?` | `null` | Inherited from ContentControl. |
| `StepItem.Description` | `string?` | `null` | A line under the title: what the step asks for. |
| `StepItem.HasError` | `bool` | `false` | Marks a step whose input was rejected, so it can be found and fixed. |
| `StepItem.Number` | `string` | `—` | The step's position, from one, as the marker shows it. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Back()` | `bool` | Moves one stage and reports whether movement occurred. |
| `Next()` | `bool` | Moves one stage and reports whether movement occurred. |
| `RefreshNavigation()` | `void` | Refreshes command availability after external validation state changes. |
| `Reset()` | `void` | Returns to the first stage and clears reached progress. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `SelectionChanged` | `SelectionChangedEventArgs` | Inherited from SelectingItemsControl. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|Steps`. Entries written as `Steps:state` are selector forms: append the pseudo-class to the type selector, such as `kit|Steps:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `Steps`, `StepItem` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBrushDanger` | Danger brush from the active theme. |
| `KitBrushDangerSubtle` | Danger Subtle brush from the active theme. |
| `KitBrushDangerText` | Danger Text brush from the active theme. |
| `KitBrushFocusRing` | Focus Ring brush from the active theme. |
| `KitBrushForeground` | Foreground brush from the active theme. |
| `KitBrushForegroundMuted` | Foreground Muted brush from the active theme. |
| `KitBrushForegroundOnAccent` | Foreground On Accent brush from the active theme. |
| `KitBrushForegroundSubtle` | Foreground Subtle brush from the active theme. |
| `KitBrushOutline` | Outline brush from the active theme. |
| `KitBrushOutlineStrong` | Outline Strong brush from the active theme. |
| `KitBrushPrimary` | Primary brush from the active theme. |
| `KitBrushPrimarySubtle` | Primary Subtle brush from the active theme. |
| `KitBrushPrimaryText` | Primary Text brush from the active theme. |
| `KitBrushSurface` | Surface brush from the active theme. |
| `KitFontSizeMd` | Font Size Md theme metric. |
| `KitFontSizeSm` | Font Size Sm theme metric. |
| `StepItem:complete` | State selector maintained by the control; use it in styles to customize that state. |
| `StepItem:current` | State selector maintained by the control; use it in styles to customize that state. |
| `StepItem:error` | State selector maintained by the control; use it in styles to customize that state. |
| `StepItem:last` | State selector maintained by the control; use it in styles to customize that state. |
| `StepItem:locked` | State selector maintained by the control; use it in styles to customize that state. |
| `StepItem:upcoming` | State selector maintained by the control; use it in styles to customize that state. |
| `Steps:first-step` | State selector maintained by the control; use it in styles to customize that state. |
| `Steps:last-step` | State selector maintained by the control; use it in styles to customize that state. |
