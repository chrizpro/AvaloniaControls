# Styling

Kit uses Avalonia properties, styles, and resources. Start with a control's appearance properties,
then share styles or override design tokens when you want the same treatment in several places.
Each component page ends with a **Styling** table identifying its tokens and supported state selectors.

## Choose the scope of your change

| What you want to change | Use | Where it goes |
| --- | --- | --- |
| One control's size, emphasis, or shape | Public properties | On the control |
| A group of controls with shared defaults | A class selector and setters | `UserControl.Styles`, `Window.Styles`, or `Application.Styles` |
| Colors or metrics throughout the application | Kit design-token overrides | `Application.Resources` |
| Colors or metrics in one area | Scoped token overrides | That view or container's `Resources` |
| An explicitly selected reusable appearance | A `ControlTheme` based on Kit's theme | `Resources`, selected with `Theme` |
| The control's visual structure | A replacement template | A control theme; see [Extending controls](/guide/extending-controls) |

The examples use this namespace on their enclosing application or view:

```xml
xmlns:kit="https://schemas.avaloniacontrols.dev/kit"
```

## Register the theme first

Keep your base Avalonia theme, add Kit, then add your application styles:

```xml
<Application.Styles>
    <FluentTheme />
    <kit:KitTheme />
    <Style Selector="kit|Button.app-action">
        <Setter Property="FontWeight" Value="Bold" />
    </Style>
</Application.Styles>
```

Kit themes its own controls. Your base theme still handles standard Avalonia controls. See
[Getting started](/guide/getting-started#register-the-theme) for the complete application setup.

## Style one control with properties

Use the appearance options already exposed by the component:

```xml
<kit:Button Content="Save changes"
            Variant="Filled" Size="Large" Shape="Pill" />

<kit:Button Content="Cancel"
            Variant="Outlined" Size="Large" />
```

`Variant`, `Size`, and `Shape` are Button options; other controls have their own properties. Check
the component's **Properties** table rather than assuming every control supports the same options.
Properties such as `Margin`, `HorizontalAlignment`, and `FontSize` use normal Avalonia rules where
the control supports them.

Setting a brush directly affects that property on that instance. A control may draw hover,
pressed, loading, or disabled states through separate template elements and tokens. For a complete
color change across states, override the relevant token family.

## Share styles with classes

Put styles in the view that owns the controls, and opt into them with `Classes`:

```xml
<UserControl xmlns="https://github.com/avaloniaui"
             xmlns:kit="https://schemas.avaloniacontrols.dev/kit">
    <UserControl.Styles>
        <Style Selector="kit|Button.settings-action">
            <Setter Property="Variant" Value="Outlined" />
            <Setter Property="Size" Value="Large" />
            <Setter Property="FontWeight" Value="Bold" />
        </Style>
        <Style Selector="kit|Button.settings-action:disabled">
            <Setter Property="Opacity" Value="0.65" />
        </Style>
    </UserControl.Styles>

    <StackPanel Orientation="Horizontal" Spacing="12">
        <kit:Button Classes="settings-action" Content="Reset" />
        <kit:Button Classes="settings-action" Content="Export" />
        <kit:Button Content="Save" Variant="Filled" Size="Large" />
    </StackPanel>
</UserControl>
```

The first two buttons share defaults. The third keeps its own appearance. Move the same styles to
`Application.Styles` to make the class available across the application.

| Selector | Matches |
| --- | --- |
| `kit|Button` | Kit buttons within the style's scope |
| `kit|Button.settings-action` | Kit buttons with that class |
| `kit|Button.settings-action:disabled` | That class while disabled |
| `kit|Button#SaveButton` | The Kit button named `SaveButton` |

Use `kit:` in element names and `kit|` in selectors. `Classes` contains space-separated class names,
without the selector's dot. Pseudo-classes such as `:disabled`, `:pointerover`, or Kit's `:loading`
describe state maintained by the control; set `IsEnabled` or `IsLoading` to change the state.
Consult the component's Styling table for the pseudo-classes it exposes.

## Style a Chip

The component table uses the same selector language. Its entries such as `Chip:checked` are not
properties; append the state to the selector. This local style gives a chip family its own surface
and keeps the selected state distinct:

```xml
<UserControl.Styles>
    <Style Selector="kit|Chip.urgent">
        <Setter Property="Background" Value="{DynamicResource KitBrushDangerSubtle}" />
        <Setter Property="BorderBrush" Value="{DynamicResource KitBrushDanger}" />
        <Setter Property="Foreground" Value="{DynamicResource KitBrushDangerText}" />
    </Style>
    <Style Selector="kit|Chip.urgent:checked">
        <Setter Property="Background" Value="{DynamicResource KitBrushDanger}" />
        <Setter Property="Foreground" Value="{DynamicResource KitBrushForegroundOnAccent}" />
    </Style>
</UserControl.Styles>

<kit:Chip Classes="urgent" Content="Overdue" />
```

`Classes="urgent"` opts into the style. `Background`, `BorderBrush`, and `Foreground` are normal
Avalonia properties inherited through `TemplatedControl`; `KitBrushDanger…` values are resources,
not property names. Use a `ControlTheme` only when the chip's visual structure must change—for
example, to replace its icon or remove-button layout.

## Change colors with design tokens

Add overrides to `Application.Resources` for application-wide branding. Define brushes for both
Light and Dark so the same controls work in either theme:

```xml
<Application.Resources>
    <ResourceDictionary>
        <ResourceDictionary.ThemeDictionaries>
            <ResourceDictionary x:Key="Light">
                <SolidColorBrush x:Key="KitBrushPrimary" Color="#0B6754" />
                <SolidColorBrush x:Key="KitBrushPrimaryHover" Color="#095744" />
                <SolidColorBrush x:Key="KitBrushPrimaryPressed" Color="#074635" />
                <SolidColorBrush x:Key="KitBrushPrimaryText" Color="#0B6754" />
                <SolidColorBrush x:Key="KitBrushPrimarySubtle" Color="#E0F3EC" />
                <SolidColorBrush x:Key="KitBrushPrimarySubtleHover" Color="#CBEBDD" />
                <SolidColorBrush x:Key="KitBrushPrimarySubtlePressed" Color="#B4DFCD" />
            </ResourceDictionary>
            <ResourceDictionary x:Key="Dark">
                <SolidColorBrush x:Key="KitBrushPrimary" Color="#137F68" />
                <SolidColorBrush x:Key="KitBrushPrimaryHover" Color="#168970" />
                <SolidColorBrush x:Key="KitBrushPrimaryPressed" Color="#0B6754" />
                <SolidColorBrush x:Key="KitBrushPrimaryText" Color="#74DEC5" />
                <SolidColorBrush x:Key="KitBrushPrimarySubtle" Color="#173C33" />
                <SolidColorBrush x:Key="KitBrushPrimarySubtleHover" Color="#204B3F" />
                <SolidColorBrush x:Key="KitBrushPrimarySubtlePressed" Color="#285B4B" />
            </ResourceDictionary>
        </ResourceDictionary.ThemeDictionaries>
    </ResourceDictionary>
</Application.Resources>
```

This changes the primary accent family; status colors and other tokens retain their Kit defaults.
`KitBrushPrimary` fills surfaces, while `KitBrushPrimaryText` colors text and outlines. Check both
against their backgrounds, including the `KitBrushForegroundOnAccent` used on filled buttons.
Focus, disabled, and selection tokens have their own roles; see the [token catalog](/guide/theming).

Use `DynamicResource` when your own UI consumes theme-dependent tokens:

```xml
<Border Background="{DynamicResource KitBrushSurfaceRaised}"
        BorderBrush="{DynamicResource KitBrushOutline}"
        BorderThickness="1" Padding="16">
    <TextBlock Text="Account settings"
               Foreground="{DynamicResource KitBrushForeground}" />
</Border>
```

`DynamicResource` follows resource and theme changes. `StaticResource` is suitable for a named
control theme that stays the same; theme-dictionary colors should use `DynamicResource`.
Set `RequestedThemeVariant="Light"`, `"Dark"`, or `"Default"` on the application or window.
`Default` follows the system setting. You can also change it in code:

```csharp
using Avalonia;
using Avalonia.Styling;

Application.Current!.RequestedThemeVariant = ThemeVariant.Dark;
```

## Scope tokens to one area

Put the same token keys in a view or container's resources to change only that area. For example,
this panel gives its text-style buttons a local green accent:

```xml
<StackPanel Spacing="12">
    <StackPanel.Resources>
        <ResourceDictionary>
            <ResourceDictionary.ThemeDictionaries>
                <ResourceDictionary x:Key="Light">
                    <SolidColorBrush x:Key="KitBrushPrimaryText" Color="#0B6754" />
                </ResourceDictionary>
                <ResourceDictionary x:Key="Dark">
                    <SolidColorBrush x:Key="KitBrushPrimaryText" Color="#74DEC5" />
                </ResourceDictionary>
            </ResourceDictionary.ThemeDictionaries>
        </ResourceDictionary>
    </StackPanel.Resources>
    <kit:Button Content="Confirm" Variant="Text" />
    <kit:Button Content="Approve" Variant="Text" />
</StackPanel>
```

Controls outside the panel keep the normal accent text color. For a complete local brand palette,
put the Light/Dark dictionaries from the previous example in `UserControl.Resources` instead of
`Application.Resources`. Resource lookup uses the closest matching resource in scope.

Keep each token's type: brush tokens need `SolidColorBrush` (or another compatible brush), while
padding and radius tokens need `Thickness` and `CornerRadius`. For example, these resources in a
view's `Resources` change default padding and medium corners within that scope:

```xml
<Thickness x:Key="KitPaddingDefault">20,12</Thickness>
<CornerRadius x:Key="KitRadiusMd">14</CornerRadius>
```

Tokens affect the properties that reference them. A Small or Large control may reference a different
size token, and a property explicitly set on a control takes precedence over a theme default.

## Reuse a named control theme

For controls that opt into a shared appearance, base a named theme on Kit's existing theme.
Place this in your view's `Resources` after Kit has been registered:

```xml
<ControlTheme x:Key="QuietAction"
              TargetType="kit:Button"
              BasedOn="{StaticResource {x:Type kit:Button}}">
    <Setter Property="Variant" Value="Outlined" />
    <Setter Property="Size" Value="Small" />
    <Setter Property="IsRippleEnabled" Value="False" />
</ControlTheme>
```

Apply it explicitly:

```xml
<kit:Button Content="Reset preferences" Theme="{StaticResource QuietAction}" />
<kit:Button Content="Save changes" />
```

`BasedOn` retains Kit's template and interaction states while sharing your defaults. A named theme
without a base must supply its own visual structure. For the complete example, see
[A reusable local control theme](/recipes/control-themes).

## Style graphs through their drawing properties

Custom-drawn charts expose brushes and rendering options rather than a template part for every
mark. Style the chart itself or individual series:

```xml
<kit:RadarChart Values="{Binding Scores}" Labels="{Binding Categories}"
                Minimum="0" Maximum="100"
                Accent="{DynamicResource KitBrushSuccess}"
                GridShape="Circle" FillOpacity="0.5"
                StrokeThickness="3" MarkerSize="8" />
```

For multiple profiles, use `ChartSeries.Brush` and `ChartSeries.Fill`. For compact trends, use
Sparkline's appearance properties. Refer to each chart's API table for its supported options.

## When a style does not take effect

| Symptom | Check |
| --- | --- |
| A Kit control has no visual presentation | Register `KitTheme` and retain the base theme. |
| A selector matches nothing | Use `kit|Button` for a Kit button; check its class/name and the style's scope. |
| A setter loses to a property on the element | Local property values override style setters; remove the local value if the style should control it. |
| A value changes only during hover or loading | Check pseudo-class styles and template elements for that state. |
| Colors stay fixed when switching themes | Use `DynamicResource` and supply the appropriate Light/Dark token resources. |
| A token override has no effect | Check its exact key, resource type, scope, and whether that control/property uses it. |
| A custom theme removes the control's presentation | Retain Kit's theme with `BasedOn`, or supply a complete template. |

Styles are resolved by property priority, state, scope, and declaration order. Adding another setter
does not override a local value or necessarily override a state-specific style. Use Avalonia's
DevTools to inspect the actual property value, matched styles, and resource scope.

Before sharing a style, check light/dark themes, keyboard focus, hover, pressed, disabled, and any
loading or validation states the component supports. Template-part selectors are control-specific;
use the documented contract when customizing them.

For Avalonia's underlying rules, see [Style selectors](https://v11.docs.avaloniaui.net/docs/reference/styles/style-selector-syntax/),
[Setter precedence](https://v11.docs.avaloniaui.net/docs/guides/styles-and-resources/setter-precedence/),
and [Theme variants](https://v11.docs.avaloniaui.net/docs/guides/styles-and-resources/how-to-use-theme-variants/).
