# Steps

## Presentation and behavior options

Related design reference: [MUI Stepper API](https://mui.com/material-ui/api/stepper/). These options use Avalonia properties and templates rather than React slots.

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

<Api :rows="[
  { name: 'CanMoveTo', type: 'Func<int, bool>?', default: 'null', summary: 'Composable policy for Next, Back, and direct step selection.' },
]" />

A multi-stage task with progress markers and one current content page. `Steps` derives from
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

## API

<Api :rows="[
  { name: 'IsLinear', type: 'bool', default: 'true', summary: 'Requires steps to be reached in order.' },
  { name: 'CanGoBack / CanGoNext', type: 'bool', summary: 'Read-only movement state.' },
  { name: 'FurthestIndex', type: 'int', summary: 'Read-only furthest stage reached.' },
  { name: 'BackCommand / NextCommand', type: 'ICommand', summary: 'Actions with automatic CanExecute updates.' },
  { name: 'StepItem.Description', type: 'string?', default: 'null', summary: 'Supporting text under the step title.' },
  { name: 'StepItem.HasError', type: 'bool', default: 'false', summary: 'Marks a rejected stage.' },
]" />

<Api kind="methods" :rows="[
  { name: 'Back() / Next()', type: 'bool', summary: 'Moves one stage and reports whether movement occurred.' },
  { name: 'Reset()', type: 'void', summary: 'Returns to the first stage and clears reached progress.' },
]" />
