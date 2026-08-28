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

| | |
| --- | --- |
| [`Button`](/components/button) | Six emphasis variants, three sizes, an icon slot on either side, and a loading state that suppresses both `Click` and `Command`. |
| [`Dropdown`](/components/dropdown) | Single-select field with label, helper and error text, two field treatments, a leading icon, a clear button and a loading state. |
| [`Card`](/components/card) | Header, media, body, expandable region, footer and action slots; three surface variants with an elevation ramp; click, selection, loading, busy and empty states. |
| `ProgressRing` | Indeterminate circular progress, used inside the three controls and usable on its own. |
| `Skeleton` | Shimmering placeholder block. |

## A note on naming

`Button` and `Card` share their names with types in `Avalonia.Controls`. In XAML the `kit:` prefix
keeps them apart. In C#, add an alias where you need both:

```csharp
using KitButton = AvaloniaControls.Kit.Controls.Button;
```
