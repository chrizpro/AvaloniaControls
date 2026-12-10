# TimelineItem Class

One entry of a Timeline: a marker on the line, a title, a time and the detail under them.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [TimelineItem](/csharp/timeline-item)

```csharp
public class TimelineItem : ContentControl
```

## Constructors

| Name | Description |
| --- | --- |
| `TimelineItem()` | Initializes a new instance of the `TimelineItem` class. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ItemSpacingProperty` | `StyledProperty<double>` | Identifies the `ItemSpacing` property. |
| `ShowConnectorsProperty` | `StyledProperty<bool>` | Identifies the `ShowConnectors` property. |
| `HeaderTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `HeaderTemplate` property. |
| `MarkerTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `MarkerTemplate` property. |
| `HeaderProperty` | `StyledProperty<object?>` | Identifies the `Header` property. |
| `TimeProperty` | `StyledProperty<string?>` | Identifies the `Time` property. |
| `MarkerProperty` | `StyledProperty<object?>` | Identifies the `Marker` property. |
| `VariantProperty` | `StyledProperty<TimelineVariant>` | Identifies the `Variant` property. |
| `TimeWidthProperty` | `StyledProperty<double>` | Identifies the `TimeWidth` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Header` | `object?` | Gets or sets the title of the entry. |
| `HeaderTemplate` | `IDataTemplate?` | Gets or sets the template for the entry title. |
| `ItemSpacing` | `double` | Gets or sets the inherited gap after this item; ignored for the final entry. |
| `Marker` | `object?` | Gets or sets a glyph inside a larger marker. |
| `MarkerTemplate` | `IDataTemplate?` | Gets or sets the template for custom marker content. |
| `ShowConnectors` | `bool` | Gets or sets whether this item's connector is shown. |
| `Time` | `string?` | Gets or sets when it happened, as it should read: 09:41, Yesterday, 12 Mar. |
| `TimeWidth` | `double` | Gets or sets the width of the time column. |
| `Variant` | `TimelineVariant` | Gets or sets the marker's color. |

## Inherited members

From [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl): see the documentation for the members it declares.

## See also

-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
