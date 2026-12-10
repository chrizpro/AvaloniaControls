# SearchBar Class

A search-oriented TextField with a search glyph and clearable text by default.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit`  
**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object?view=net-9.0) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layoutable) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [TextBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TextBox) → [TextField](/csharp/text-field) → [SearchBar](/csharp/search-bar)

```csharp
public class SearchBar : TextField
```

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var search = new SearchBar { Label = "Search" };

search.Submitted += (_, _) => System.Diagnostics.Debug.WriteLine(search.Text);
```

## Constructors

| Name | Description |
| --- | --- |
| `SearchBar()` | Initializes a new instance of the `SearchBar` class. |

## Inherited members

From [TextField](/csharp/text-field): see the documentation for the members it declares.

## See also

- [SearchBar component](/components/search-bar)
-[AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
