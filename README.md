# AvaloniaControls.Kit

A cross-platform Avalonia control library built on design tokens. The same assembly runs on
desktop, Android, iOS and WebAssembly.

The first release ships three controls:

| Control | What it does |
|---|---|
| **Button** | Six emphasis variants, three sizes, an icon slot on either side, pill/square shapes, and a loading state that suppresses both `Click` and `Command`. |
| **Dropdown** | Single-select field with label, helper and error text, two field treatments, a leading icon, a clear button and a loading state. Derives from `ComboBox`. |
| **Card** | Header, media, body, expandable region, footer and action slots; three surface variants with an elevation ramp; click, selection, loading, busy and empty states. |

Plus two primitives — `ProgressRing` and `Skeleton` — and the token set everything resolves through.

## Install

```
dotnet add package AvaloniaControls.Kit
```

## Set up

Add `KitTheme` to your application styles, after whichever base theme styles the built-in Avalonia
controls. The library themes its own controls and leaves the rest to your base theme.

```xml
<Application xmlns="https://github.com/avaloniaui"
             xmlns:kit="https://schemas.avaloniacontrols.dev/kit">
    <Application.Styles>
        <FluentTheme />
        <kit:KitTheme />
    </Application.Styles>
</Application>
```

One XAML namespace covers the whole library:

```xml
xmlns:kit="https://schemas.avaloniacontrols.dev/kit"
```

## Use

```xml
<kit:Card Title="Quarterly report" Subtitle="Updated 2 minutes ago" IsExpandable="True">
    <TextBlock Text="Revenue is up 12% on the previous quarter." TextWrapping="Wrap" />

    <kit:Card.ExpandedContent>
        <TextBlock Text="Growth came mostly from renewals." TextWrapping="Wrap" />
    </kit:Card.ExpandedContent>

    <kit:Card.Actions>
        <StackPanel Orientation="Horizontal" Spacing="8">
            <kit:Button Content="Dismiss" Variant="Text" Size="Small" />
            <kit:Button Content="Open" Size="Small" />
        </StackPanel>
    </kit:Card.Actions>
</kit:Card>
```

## Theming

No control template in this library contains a literal colour. Every value resolves through a named
token, so restyling the whole set means redefining a handful of resources rather than forking a
template. Override any token by declaring a resource with the same key:

```xml
<Application.Resources>
    <ResourceDictionary>
        <ResourceDictionary.ThemeDictionaries>
            <ResourceDictionary x:Key="Light">
                <SolidColorBrush x:Key="KitBrushPrimary" Color="#FF0E7C66" />
                <SolidColorBrush x:Key="KitBrushPrimaryHover" Color="#FF0B6754" />
                <SolidColorBrush x:Key="KitBrushPrimaryText" Color="#FF0B6754" />
            </ResourceDictionary>
            <ResourceDictionary x:Key="Dark">
                <SolidColorBrush x:Key="KitBrushPrimary" Color="#FF2AA189" />
                <SolidColorBrush x:Key="KitBrushPrimaryHover" Color="#FF3FB89F" />
                <SolidColorBrush x:Key="KitBrushPrimaryText" Color="#FF3FB89F" />
            </ResourceDictionary>
        </ResourceDictionary.ThemeDictionaries>
    </ResourceDictionary>
</Application.Resources>
```

Token families: `KitBrush*` (surfaces, outlines, foreground, accent, status, states),
`KitSpacing1`–`8`, `KitRadiusSm`/`Md`/`Lg`/`Xl`/`Pill`, `KitFontSizeXs`–`2Xl`,
`KitControlHeightSm`/`Md`/`Lg`, `KitShadow0`–`4`, `KitDurationFast`/`Normal`/`Slow`.

## This repository

| Project | Purpose |
|---|---|
| `AvaloniaControls.Kit` | The library. Packs to NuGet. References only the core `Avalonia` package, which is what lets one assembly serve every target. |
| `AvaloniaControls.Kit.Tests` | Headless tests. Beyond the behaviour assertions they generate the documentation site's token stylesheet and every figure it embeds. |
| `AvaloniaControls` | The playground application — the interactive part of the docs, embedded in each component page. |
| `AvaloniaControls.Desktop` / `.Browser` / `.Android` / `.iOS` | Heads that host the playground. |
| `docs/` | The documentation site: VitePress, static HTML, with the playground embedded per page. |

### The documentation site

Prose and API reference are static HTML, so they load instantly, deep-link, and answer `Ctrl+F`.
The interactive playgrounds are the Avalonia application compiled to WebAssembly and embedded in an
iframe, downloaded only when someone asks for it.

Nothing on the site is hand-copied from the library:

- **Figures** are frames painted by the real controls, rendered headlessly at 2x by the test suite
  into `docs/public/snapshots`.
- **The palette** is resolved from the live theme by `TokenCssExport` and written out as CSS custom
  properties, so the site cannot drift from the library.

```sh
dotnet test              # regenerate the token stylesheet and every figure
npm run docs:playground  # publish the WebAssembly playground (slow; only when the app changes)
npm run docs:dev         # serve the site with hot reload
npm run docs:full        # playground + static build, as CI does it
```

### Tests and snapshots

```sh
dotnet test
```

Writes published figures to `docs/public/snapshots` and review-only images to
`artifacts/snapshots` — the latter is how the control themes get reviewed without launching a UI.

### Running the app directly

```sh
dotnet run --project AvaloniaControls.Desktop   # the playground, natively
dotnet run --project AvaloniaControls.Browser   # the playground, in a browser
```

### Packing

```sh
dotnet pack AvaloniaControls.Kit -c Release
```

## Requirements

- .NET 10
- Avalonia 11.3

## Licence

MIT.
