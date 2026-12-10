# Getting started

## Install

```sh
dotnet add package AvaloniaControls.Kit
```

Requires .NET 10 and Avalonia 11.3.

## Register the theme

Add `KitTheme` to your application styles, after whichever base theme styles the built-in Avalonia
controls. The library themes its own controls and leaves everything else to your base theme, so it
drops into an existing app without taking anything over.

```xml
<Application xmlns="https://github.com/avaloniaui"
             xmlns:kit="https://schemas.avaloniacontrols.dev/kit"
             x:Class="MyApp.App">
    <Application.Styles>
        <FluentTheme />
        <kit:KitTheme />
    </Application.Styles>
</Application>
```

## One namespace

A single XAML namespace covers every control, primitive and converter in the library:

```xml
xmlns:kit="https://schemas.avaloniacontrols.dev/kit"
```

## Use a control

```xml
<StackPanel Spacing="12">
    <kit:Button Content="Save changes" Variant="Filled" />

    <kit:Dropdown Label="Environment"
                  PlaceholderText="Choose one"
                  ItemsSource="{Binding Environments}"
                  SelectedItem="{Binding Environment}"
                  IsClearable="True" />

    <kit:Card Title="Quarterly report" Subtitle="Updated 2 minutes ago">
        <TextBlock Text="Revenue is up 12% on the previous quarter." TextWrapping="Wrap" />
    </kit:Card>
</StackPanel>
```

## What is in the box

The library covers the pieces of an application rather than one isolated control family:

| Family | Start with |
| --- | --- |
| Actions and forms | [`Button`](/components/button), [`TextField`](/components/text-field), [`Dropdown`](/components/dropdown), [`Slider`](/components/slider), [`DateTimeField`](/components/date-time-field), [`TimeField`](/components/time-field), [`ColorPicker`](/components/color-picker) |
| Data and content | [`DataGrid`](/components/data-grid), [`Card`](/components/card), [`SectionedList`](/components/sectioned-list), [`RichTextEditor`](/components/rich-text-editor) |
| Navigation | [`NavigationStack`](/components/navigation-stack), [`NavigationDrawer`](/components/navigation-drawer), [`Tabs`](/components/tabs), [`Carousel`](/components/carousel) |
| Mobile interaction | [`Sheet`](/components/sheet), [`ActionSheet`](/components/action-sheet), [`PullToRefresh`](/components/pull-to-refresh), [`SwipeActionRow`](/components/swipe-action-row) |
| Feedback | [`Alert`](/components/alert), [`ToastHost`](/components/toast-host), progress and skeleton primitives |
| Visualization | [`BarChart`](/components/bar-chart), [`LineChart`](/components/line-chart), [`PieChart`](/components/pie-chart), [`ScatterPlot`](/components/scatter-plot) |

The [API design guide](/guide/api-design) explains how properties, methods, events, templates, and
subclass hooks fit together. [Extending controls](/guide/extending-controls) shows the least invasive
way to change appearance or behavior. [Styling](/guide/styling) shows how to use properties,
style classes, scoped resources, and reusable control themes.

## A note on naming

`Button` and `Card` share their names with types in `Avalonia.Controls`. In XAML the `kit:` prefix
keeps them apart. In C#, add an alias where you need both:

```csharp
using KitButton = AvaloniaControls.Kit.Controls.Button;
```
