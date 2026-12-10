# AccordionItem Class

A disclosure panel with an independent header and body: one item of an Accordion, or a standalone panel.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [HeaderedContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_HeaderedContentControl) → [AccordionItem](/csharp/accordion-item)

```csharp
public class AccordionItem : HeaderedContentControl
```

## Constructors

| Name | Description |
| --- | --- |
| `AccordionItem()` | Initializes a new instance of the `AccordionItem` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `IsExpandedProperty` | `StyledProperty<bool>` | Identifies the `IsExpanded` property. |
| `SubtitleProperty` | `StyledProperty<string?>` | Identifies the `Subtitle` property. |
| `HeaderPaddingProperty` | `StyledProperty<Thickness>` | Identifies the `HeaderPadding` property. |
| `ContentPaddingProperty` | `StyledProperty<Thickness>` | Identifies the `ContentPadding` property. |
| `IsHeaderEnabledProperty` | `StyledProperty<bool>` | Identifies the `IsHeaderEnabled` property. |
| `ShowExpandIconProperty` | `StyledProperty<bool>` | Identifies the `ShowExpandIcon` property. |
| `ShowDividerProperty` | `StyledProperty<bool>` | Identifies the `ShowDivider` property. |
| `ExpandIconProperty` | `StyledProperty<object?>` | Identifies the `ExpandIcon` property. |
| `CollapseIconProperty` | `StyledProperty<object?>` | Identifies the `CollapseIcon` property. |
| `IndicatorTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `IndicatorTemplate` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CollapseIcon` | `object?` | Gets or sets the indicator content when expanded. The default is `"⌃"`. |
| `ContentPadding` | `Thickness` | Gets or sets the padding around the disclosed content. The default is `new Thickness(16`. |
| `ExpandIcon` | `object?` | Gets or sets the indicator content when collapsed. The default is `"⌄"`. |
| `HeaderPadding` | `Thickness` | Gets or sets the padding around the header. The default is `new Thickness(16`. |
| `IndicatorTemplate` | `IDataTemplate?` | Gets or sets the template for the expansion indicator. |
| `IsExpanded` | `bool` | Gets or sets whether the body is visible. |
| `IsHeaderEnabled` | `bool` | Allows header activation. The default is `true`. |
| `ShowDivider` | `bool` | Shows the rule between the header and body. The default is `true`. |
| `ShowExpandIcon` | `bool` | Shows the expansion indicator. The default is `true`. |
| `Subtitle` | `string?` | Gets or sets the optional supporting text beside the header. |

## Methods

| Name | Description |
| --- | --- |
| `Collapse()` | Closes the body while preserving an existing binding. |
| `Expand()` | Opens the body while preserving an existing binding. |
| `protected virtual OnCollapsed()` | Raises Collapsed. |
| `protected virtual OnCollapsing(CancelEventArgs)` | Raises the cancelable closing event. |
| `protected virtual OnExpanded()` | Raises Expanded. |
| `protected virtual OnExpanding(CancelEventArgs)` | Raises the cancelable opening event. |
| `Toggle()` | Changes the disclosure state. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Collapsed` | `EventArgs` | Occurs after the body closes. |
| `Collapsing` | `CancelEventArgs` | Occurs before closing. |
| `Expanded` | `EventArgs` | Occurs after the body opens. |
| `Expanding` | `CancelEventArgs` | Occurs before opening. |

## Inherited members

From [HeaderedContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_HeaderedContentControl): see the documentation for the members it declares.

## See also

- [AccordionItem component](/components/accordion)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
