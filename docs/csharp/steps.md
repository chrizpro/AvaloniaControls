# Steps Class

A task in numbered steps — a checkout, an onboarding, a form too long for one screen — with the progress through them drawn as a row of markers above the current step's content.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl) → [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl) → [TabControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TabControl) → [Steps](/csharp/steps)

```csharp
public class Steps : TabControl
```

## Remarks

Derives from TabControl: a step is a tab with a different header, so items, selection and the content host are the framework's. What is new is the order. With IsLinear a step cannot be reached before the one in front of it. Named Steps to keep it apart from the plus-and-minus buttons of NumericField.

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var steps = new Steps
{
    IsLinear = true,
    Items =
    {
        new StepItem { Header = "Account" },
        new StepItem { Header = "Plan" },
        new StepItem { Header = "Review" },
    },
};

steps.NextCommand.Execute(null);
```

## Constructors

| Name | Description |
| --- | --- |
| `Steps()` | Initializes a new instance of the `Steps` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `CanMoveToProperty` | `StyledProperty<Func<int, bool>?>` | Identifies the `CanMoveTo` property. |
| `IsLinearProperty` | `StyledProperty<bool>` | Identifies the `IsLinear` property. |
| `CanGoBackProperty` | `DirectProperty<Steps, bool>` | Identifies the `CanGoBack` property. |
| `CanGoNextProperty` | `DirectProperty<Steps, bool>` | Identifies the `CanGoNext` property. |
| `FurthestIndexProperty` | `DirectProperty<Steps, int>` | Identifies the `FurthestIndex` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `BackCommand` | `ICommand` | Gets a command that moves to the previous step. |
| `CanGoBack` | `bool` | Gets whether there is a step before the current one. |
| `CanGoNext` | `bool` | Gets whether there is a step after the current one. |
| `CanMoveTo` | `Func<int, bool>?` | Gets or sets the composable policy for Next, Back, and direct step selection. The default is `null`. |
| `FurthestIndex` | `int` | Gets the furthest step reached so far. |
| `IsLinear` | `bool` | Gets or sets whether steps are taken in order. The default is `true`. |
| `NextCommand` | `ICommand` | Gets a command that moves to the next step. |

## Methods

| Name | Description |
| --- | --- |
| `Back()` | Moves to the previous step, if there is one. |
| `Next()` | Moves to the next step, if there is one. |
| `protected virtual OnCanMoveTo(int)` | Checks the composed navigation policy. |
| `RefreshNavigation()` | Refreshes command availability after external validation state changes. |
| `Reset()` | Returns to the first step and forgets how far the task had got. |

## Inherited members

From [TabControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TabControl): see the documentation for the members it declares.

## See also

- [Steps component](/components/steps)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
