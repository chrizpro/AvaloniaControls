# Card Class



**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [Card](/csharp/card)

```csharp
public class Card : ContentControl
```

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var card = new Card
{
    Title = "Pro plan",
    Subtitle = "Billed monthly",
    Variant = CardVariant.Outlined,
    IsClickable = true,
    Content = new TextBlock { Text = "Unlimited projects" },
};

card.Click += (_, _) => System.Diagnostics.Debug.WriteLine("Card activated");
```

## Constructors

| Name | Description |
| --- | --- |
| `Card()` | Initializes a new instance of the `Card` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `VariantProperty` | `StyledProperty<CardVariant>` | Identifies the `Variant` property. |
| `ElevationProperty` | `StyledProperty<int>` | Identifies the `Elevation` property. |
| `HeaderProperty` | `StyledProperty<object?>` | Identifies the `Header` property. |
| `HeaderTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `HeaderTemplate` property. |
| `TitleProperty` | `StyledProperty<string?>` | Identifies the `Title` property. |
| `SubtitleProperty` | `StyledProperty<string?>` | Identifies the `Subtitle` property. |
| `IconProperty` | `StyledProperty<object?>` | Identifies the `Icon` property. |
| `IconTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `IconTemplate` property. |
| `MediaProperty` | `StyledProperty<object?>` | Identifies the `Media` property. |
| `MediaTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `MediaTemplate` property. |
| `MediaPlacementProperty` | `StyledProperty<CardMediaPlacement>` | Identifies the `MediaPlacement` property. |
| `MediaSizeProperty` | `StyledProperty<double>` | Identifies the `MediaSize` property. |
| `FooterProperty` | `StyledProperty<object?>` | Identifies the `Footer` property. |
| `FooterTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `FooterTemplate` property. |
| `ActionsProperty` | `StyledProperty<object?>` | Identifies the `Actions` property. |
| `ActionsAlignmentProperty` | `StyledProperty<CardActionsAlignment>` | Identifies the `ActionsAlignment` property. |
| `IsClickableProperty` | `StyledProperty<bool>` | Identifies the `IsClickable` property. |
| `CommandProperty` | `StyledProperty<ICommand?>` | Identifies the `Command` property. |
| `CommandParameterProperty` | `StyledProperty<object?>` | Identifies the `CommandParameter` property. |
| `IsSelectableProperty` | `StyledProperty<bool>` | Identifies the `IsSelectable` property. |
| `IsSelectedProperty` | `StyledProperty<bool>` | Identifies the `IsSelected` property. |
| `ClickEvent` | `RoutedEvent<RoutedEventArgs>` | Identifies the `Click` routed event. |
| `IsExpandableProperty` | `StyledProperty<bool>` | Identifies the `IsExpandable` property. |
| `IsExpandedProperty` | `StyledProperty<bool>` | Identifies the `IsExpanded` property. |
| `ExpandedContentProperty` | `StyledProperty<object?>` | Identifies the `ExpandedContent` property. |
| `ExpandedContentTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `ExpandedContentTemplate` property. |
| `ExpandedEvent` | `RoutedEvent<RoutedEventArgs>` | Identifies the `Expanded` routed event. |
| `CollapsedEvent` | `RoutedEvent<RoutedEventArgs>` | Identifies the `Collapsed` routed event. |
| `IsLoadingProperty` | `StyledProperty<bool>` | Identifies the `IsLoading` property. |
| `IsBusyProperty` | `StyledProperty<bool>` | Identifies the `IsBusy` property. |
| `BusyContentProperty` | `StyledProperty<object?>` | Identifies the `BusyContent` property. |
| `EmptyContentProperty` | `StyledProperty<object?>` | Identifies the `EmptyContent` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Actions` | `object?` | Gets or sets the action strip at the bottom of the card. |
| `ActionsAlignment` | `CardActionsAlignment` | Gets or sets the horizontal arrangement of Actions. The default is `CardActionsAlignment.End`. |
| `BusyContent` | `object?` | Gets or sets the optional message shown beside the progress ring while IsBusy is set. |
| `Command` | `ICommand?` | Gets or sets the command run when a clickable card is activated. |
| `CommandParameter` | `object?` | Gets or sets the parameter passed to Command. |
| `Elevation` | `int` | Gets or sets the shadow depth from 0 (flat) to 4, coerced into that range. The default is `1`. |
| `EmptyContent` | `object?` | Gets or sets the content shown in place of the body when Content is null and the card is not loading. |
| `ExpandedContent` | `object?` | Gets or sets the content revealed when the card is expanded. |
| `ExpandedContentTemplate` | `IDataTemplate?` | Gets or sets the template used to render ExpandedContent. |
| `Footer` | `object?` | Gets or sets the content below the body, separated by a divider. |
| `FooterTemplate` | `IDataTemplate?` | Gets or sets the template used to render Footer. |
| `Header` | `object?` | Gets or sets the arbitrary header content. |
| `HeaderTemplate` | `IDataTemplate?` | Gets or sets the template used to render Header. |
| `Icon` | `object?` | Gets or sets the leading header adornment - a glyph, image or any control. |
| `IconTemplate` | `IDataTemplate?` | Gets or sets the template used to render Icon. |
| `IsBusy` | `bool` | Gets or sets whether the card is dimmed and covered by a progress ring while its content stays in place. |
| `IsClickable` | `bool` | Gets or sets whether the whole card can be activated. A clickable card takes focus, responds to hover, and raises Click and runs Command on pointer, Enter or Space. |
| `IsExpandable` | `bool` | Gets or sets whether the header shows a chevron that opens and closes ExpandedContent. |
| `IsExpanded` | `bool` | Gets or sets whether the expandable region is open. |
| `IsLoading` | `bool` | Gets or sets whether the card's slots are replaced by shimmering placeholders shaped like them. |
| `IsSelectable` | `bool` | Gets or sets whether the card can be selected. |
| `IsSelected` | `bool` | Gets or sets whether the card is currently selected. |
| `Media` | `object?` | Gets or sets the media content - typically an Image. |
| `MediaPlacement` | `CardMediaPlacement` | Gets or sets where the media sits relative to the body. |
| `MediaSize` | `double` | Gets or sets the height of top/bottom media, or width of left/right media. The default is `double.NaN`. |
| `MediaTemplate` | `IDataTemplate?` | Gets or sets the template used to render Media. |
| `Subtitle` | `string?` | Gets or sets the secondary header line, rendered muted beneath the title. |
| `Title` | `string?` | Gets or sets the primary header line. |
| `Variant` | `CardVariant` | Gets or sets the surface treatment. |

## Methods

| Name | Description |
| --- | --- |
| `Activate()` | Activates the card exactly as pointer or keyboard input would. |
| `Collapse()` | Closes the expandable region. |
| `Expand()` | Opens the expandable region. |
| `protected virtual OnActivated()` | Raises the clickable card event. |
| `protected virtual OnCollapsing(CancelEventArgs)` | Raises Collapsing. |
| `protected virtual OnExpanding(CancelEventArgs)` | Raises Expanding. |
| `ToggleExpansion()` | Toggles the expandable region. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Click` | `RoutedEventArgs` | Occurs when a clickable card is activated. |
| `Collapsed` | `RoutedEventArgs` | Occurs after the expandable region has been closed. |
| `Collapsing` | `CancelEventArgs` | Occurs before the expandable region closes. |
| `Expanded` | `RoutedEventArgs` | Occurs after the expandable region has been opened. |
| `Expanding` | `CancelEventArgs` | Occurs before the expandable region opens. |

## Inherited members

From [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl): see the documentation for the members it declares.

## See also

- [Card component](/components/card)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
