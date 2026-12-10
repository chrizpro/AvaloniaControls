# Card

## Overview

A surface that groups related content. Header, media, body, expandable region, footer and action
slots; three surface treatments with an elevation ramp; and click, selection, loading, busy and
empty states.

## Examples

```xml
<kit:Card Title="Quarterly report" Subtitle="Updated 2 minutes ago">
    <TextBlock Text="Revenue is up 12% on the previous quarter." TextWrapping="Wrap" />
</kit:Card>
```

Every slot is optional and the layout closes up around whatever is left, so the same control covers
a plain padded surface at one end and a media-and-actions tile at the other.

::: tip Every example on this page is the real control
The still images are frames rendered by the test suite from the actual controls. Press **Try it** on
any of them and the same controls start running in place, compiled to WebAssembly — and the
**Desktop / Tablet / Phone** switch runs that same example at real device dimensions with the touch
code path forced. One example runs at a time, so the page stays light.
:::

### Surfaces

<Example
  example="card-surfaces"
  poster="/snapshots/card-surfaces-light.png"
  posterDark="/snapshots/card-surfaces-dark.png"
  :height="470" />

| Variant | Treatment |
| --- | --- |
| `Elevated` | Raised surface with a drop shadow from `Elevation` (0–4). The default. |
| `Outlined` | Flat surface with a hairline border and no shadow. |
| `Filled` | Tinted surface with neither border nor shadow. |

In dark mode the raised surface is *lighter* than the page rather than relying on the shadow, which
is nearly invisible against a near-black background. Switch the site to dark and watch what the
elevation ramp actually moves.

### Structure

`Title`, `Subtitle` and `Icon` are shorthand for the header; set `Header` instead when you need
arbitrary content there. `Footer` sits below the body under a divider, and `Actions` is the strip at
the bottom.

<Example
  example="card-structure"
  poster="/snapshots/card-structure-light.png"
  posterDark="/snapshots/card-structure-dark.png"
  :height="600"
  caption="Turn slots off one at a time — nothing leaves a gap behind it." />

```xml
<kit:Card Title="Quarterly report" Subtitle="Updated 2 minutes ago" Icon="◆">
    <TextBlock Text="Revenue is up 12% on the previous quarter." TextWrapping="Wrap" />

    <kit:Card.Footer>
        <TextBlock Text="Source: finance warehouse" FontSize="12" />
    </kit:Card.Footer>

    <kit:Card.Actions>
        <StackPanel Orientation="Horizontal" Spacing="8">
            <kit:Button Content="Dismiss" Variant="Text" Size="Small" />
            <kit:Button Content="Open" Size="Small" />
        </StackPanel>
    </kit:Card.Actions>
</kit:Card>
```

`ActionsAlignment` moves the strip: `Start`, `Center`, `End` (the default, matching platform dialog
convention) or `Stretch`.

### Media

Media bleeds to the card's edges rather than sitting inside the padding, and docks on any side.
`MediaSize` sets the height for `Top` and `Bottom`, and the width for `Left` and `Right`; leave it
unset to let the media size itself.

<Example
  example="card-media"
  poster="/snapshots/card-media-light.png"
  posterDark="/snapshots/card-media-dark.png"
  :height="540"
  caption="Move MediaPlacement around — the corner radius follows the media to whichever edge it lands on." />

```xml
<kit:Card Title="Sales by region" MediaPlacement="Left" MediaSize="88">
    <kit:Card.Media>
        <Image Source="{Binding Thumbnail}" Stretch="UniformToFill" />
    </kit:Card.Media>
    <TextBlock Text="Up 12% quarter on quarter." TextWrapping="Wrap" />
</kit:Card>
```

### Interaction

`IsClickable` makes the whole surface activatable: it becomes a tab stop, responds to Enter and
Space, raises `Click` and runs `Command`. `IsSelectable` makes activation toggle `IsSelected`, which
draws a selection ring. The two combine. A card that is neither is not a tab stop and shows no
interactive affordance, which is the default.

<Example
  example="card-interaction"
  poster="/snapshots/card-interaction-light.png"
  posterDark="/snapshots/card-interaction-dark.png"
  :height="560"
  caption="Run it, press the card, then turn the action strip on and press Open instead — the count does not move." />

Two details usually go wrong, and the example above demonstrates both rather than asserting them:

- A press that lands on a `Button`, `TextBox`, `ComboBox` or slider **inside** the card does not
  also activate the card. Buttons in your action strip behave normally.
- On a card that is both clickable and expandable, the chevron toggles expansion **without** running
  the card's command.

```xml
<kit:Card Title="Deployment"
          IsClickable="True"
          Command="{Binding OpenCommand}"
          CommandParameter="{Binding Deployment}" />
```

### Expanding

`IsExpandable` puts a chevron in the header that reveals `ExpandedContent` over
`KitDurationNormal`. `IsExpanded` binds two-way and raises `Expanded` and `Collapsed`.

<Example
  example="card-expanding"
  poster="/snapshots/card-expanding-light.png"
  posterDark="/snapshots/card-expanding-dark.png"
  :height="500"
  caption="The transition is real — the still frames above are only its two ends." />

The region is measured and animated to its content height, then released back to auto so it keeps
tracking content that changes size afterwards.

### Loading, busy and empty

These three look similar and mean different things.

<Example
  example="card-states"
  poster="/snapshots/card-states-section-light.png"
  posterDark="/snapshots/card-states-section-dark.png"
  :height="520" />

**`IsLoading`** is for a first load, when there is nothing worth showing yet. The card replaces its
slots with a skeleton shaped like them, so it does not visibly jump when the content arrives.

**`IsBusy`** is for a refresh, when the stale content is still useful. It stays on screen behind a
scrim with a progress ring, and activation is blocked while it is set.

**`EmptyContent`** shows when `Content` is null and the card is not loading — the place for "no
results" and a way out of it.

```xml
<kit:Card Title="Results" IsLoading="{Binding IsFirstLoad}" IsBusy="{Binding IsRefreshing}">
    <kit:Card.EmptyContent>
        <StackPanel Spacing="8">
            <TextBlock Text="No results" HorizontalAlignment="Center" />
            <kit:Button Content="Clear filters" Variant="Text" Size="Small" />
        </StackPanel>
    </kit:Card.EmptyContent>
</kit:Card>
```

The same interaction path is available from code: `Activate()` mirrors pointer/keyboard
activation, while `Expand()`, `Collapse()`, and `ToggleExpansion()` preserve bindings and honor the
cancelable `Expanding` / `Collapsing` lifecycle. Derived card families can override the matching
protected hooks.

### Size

<Figure src="/snapshots/fig-card-sizes-light.png" dark="/snapshots/fig-card-sizes-dark.png" alt="Three cards with small, medium and large inner padding" />

```xml
<kit:Card Size="Large" Title="Plan">...</kit:Card>
```

`Size` sets the room inside the card: 12 pixels for `Small`, the standard padding for `Medium`, and 28 pixels for `Large`.

## Usage notes

### Platform notes

<div class="kit-platforms">
  <div class="kit-platform">
    <span class="kit-platform__name">Desktop</span>
    <span>A clickable elevated card lifts a shadow step on hover and settles on press. The focus ring and selection ring are drawn outside the surface so they read on every variant.</span>
  </div>
  <div class="kit-platform">
    <span class="kit-platform__name">Mobile</span>
    <span>The hover lift does not exist on touch, so a clickable card picks up a border instead — the affordance has to survive the loss of hover, not merely degrade. In a compact window the padding drops to <code>KitCardPaddingCompact</code> and the radius to <code>KitRadiusMd</code>. Switch any example above to <strong>Phone</strong> to see it. See <a href="/guide/adaptive">the adaptive axis</a>.</span>
  </div>
</div>

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Actions` | `object?` | `null` | The action strip. |
| `ActionsAlignment` | [`CardActionsAlignment`](/csharp/card-actions-alignment) | `End` | Start, Center, End or Stretch. |
| `BusyContent` | `object?` | `null` | Scrim and progress ring over live content; blocks activation. |
| `Command` | `ICommand?` | `null` | Run on activation when IsClickable is set. |
| `CommandParameter` | `object?` | `null` | Run on activation when IsClickable is set. |
| `Content` | `object?` | `null` | Inherited from ContentControl. |
| `Elevation` | `int` | `1` | Shadow depth 0-4, clamped. Elevated variant only. |
| `EmptyContent` | `object?` | `null` | Shown when Content is null and the card is not loading. |
| `ExpandedContent` | `object?` | `null` | Content revealed when expanded. |
| `ExpandedContentTemplate` | `IDataTemplate?` | `null` | Template used to render ExpandedContent. |
| `Footer` | `object?` | `null` | Content below the body, under a divider. |
| `FooterTemplate` | `IDataTemplate?` | `null` | Content below the body, under a divider. |
| `Header` | `object?` | `null` | Arbitrary header content, replacing the title and subtitle shorthand. |
| `HeaderTemplate` | `IDataTemplate?` | `null` | Arbitrary header content, replacing the title and subtitle shorthand. |
| `Icon` | `object?` | `null` | Leading header adornment. |
| `IconTemplate` | `IDataTemplate?` | `null` | Leading header adornment. |
| `IsBusy` | `bool` | `false` | Scrim and progress ring over live content; blocks activation. |
| `IsClickable` | `bool` | `false` | Makes the surface activatable and a tab stop; raises Click and runs Command. |
| `IsExpandable` | `bool` | `false` | Adds a chevron to the header. |
| `IsExpanded` | `bool` | `false` | Whether the expandable region is open. Binds two-way; raises Expanded and Collapsed. |
| `IsLoading` | `bool` | `false` | Replaces the slots with a skeleton shaped like them. |
| `IsSelectable` | `bool` | `false` | Activation toggles IsSelected. |
| `IsSelected` | `bool` | `false` | Draws a selection ring. Binds two-way. |
| `Media` | `object?` | `null` | Edge-to-edge media slot. |
| `MediaPlacement` | [`CardMediaPlacement`](/csharp/card-media-placement) | `Top` | Top, Left, Right or Bottom. |
| `MediaSize` | `double` | `NaN` | Height for top/bottom media, width for left/right. Unset lets the media size itself. |
| `MediaTemplate` | `IDataTemplate?` | `null` | Edge-to-edge media slot. |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | The padding inside the card. |
| `Subtitle` | `string?` | `null` | Header shorthand. Ignored when Header is set. |
| `Title` | `string?` | `null` | Header shorthand. Ignored when Header is set. |
| `Variant` | [`CardVariant`](/csharp/card-variant) | `Elevated` | Elevated, Outlined or Filled. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Activate()` | `bool` | Runs selection, Click, and Command exactly as user activation would. |
| `Collapse()` | `bool` | Requests an expansion transition and reports whether it committed. |
| `Expand()` | `bool` | Requests an expansion transition and reports whether it committed. |
| `ToggleExpansion()` | `bool` | Opens or closes the expandable region. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `Click` | `RoutedEventArgs` | A clickable card was activated. |
| `Expanded` | `RoutedEventArgs` | The expandable state changed. |
| `Collapsed` | `RoutedEventArgs` | The expandable state changed. |
| `Expanding` | `CancelEventArgs` | Cancelable events before the expandable state changes. |
| `Collapsing` | `CancelEventArgs` | Cancelable events before the expandable state changes. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|Card`. Entries written as `Card:state` are selector forms: append the pseudo-class to the type selector, such as `kit|Card:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `Card` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBorderThin` | Border Thin theme metric. |
| `KitBrushFocusRing` | Focus Ring brush from the active theme. |
| `KitBrushForeground` | Foreground brush from the active theme. |
| `KitBrushForegroundMuted` | Foreground Muted brush from the active theme. |
| `KitBrushForegroundSubtle` | Foreground Subtle brush from the active theme. |
| `KitBrushOutline` | Outline brush from the active theme. |
| `KitBrushOutlineStrong` | Outline Strong brush from the active theme. |
| `KitBrushPrimarySubtle` | Primary Subtle brush from the active theme. |
| `KitBrushScrim` | Scrim brush from the active theme. |
| `KitBrushSelectionRing` | Selection Ring brush from the active theme. |
| `KitBrushSurfaceRaised` | Surface Raised brush from the active theme. |
| `KitBrushSurfaceSunken` | Surface Sunken brush from the active theme. |
| `KitBrushSurfaceVariant` | Surface Variant brush from the active theme. |
| `KitCardChevronTheme` | ControlTheme resource used by this component. |
| `KitCardPadding` | Card Padding theme metric. |
| `KitCardPaddingCompact` | Card Padding Compact theme metric. |
| `KitFontSizeLg` | Font Size Lg theme metric. |
| `KitFontSizeMd` | Font Size Md theme metric. |
| `KitFontSizeSm` | Font Size Sm theme metric. |
| `KitRadiusLg` | Radius Lg theme metric. |
| `KitRadiusMd` | Radius Md theme metric. |
| `KitRadiusPill` | Radius Pill theme metric. |
| `KitShadow0` | Shadow0 theme metric. |
| `KitShadow1` | Shadow1 theme metric. |
| `KitShadow2` | Shadow2 theme metric. |
| `KitShadow3` | Shadow3 theme metric. |
| `KitShadow4` | Shadow4 theme metric. |
| `Card:busy` | State selector maintained by the control; use it in styles to customize that state. |
| `Card:clickable` | State selector maintained by the control; use it in styles to customize that state. |
| `Card:elev-0` | State selector maintained by the control; use it in styles to customize that state. |
| `Card:elev-1` | State selector maintained by the control; use it in styles to customize that state. |
| `Card:elev-2` | State selector maintained by the control; use it in styles to customize that state. |
| `Card:elev-3` | State selector maintained by the control; use it in styles to customize that state. |
| `Card:elev-4` | State selector maintained by the control; use it in styles to customize that state. |
| `Card:elevated` | State selector maintained by the control; use it in styles to customize that state. |
| `Card:empty` | State selector maintained by the control; use it in styles to customize that state. |
| `Card:expandable` | State selector maintained by the control; use it in styles to customize that state. |
| `Card:expanded` | State selector maintained by the control; use it in styles to customize that state. |
| `Card:filled` | State selector maintained by the control; use it in styles to customize that state. |
| `Card:has-actions` | State selector maintained by the control; use it in styles to customize that state. |
| `Card:has-footer` | State selector maintained by the control; use it in styles to customize that state. |
| `Card:has-header` | State selector maintained by the control; use it in styles to customize that state. |
| `Card:has-icon` | State selector maintained by the control; use it in styles to customize that state. |
| `Card:has-media` | State selector maintained by the control; use it in styles to customize that state. |
| `Card:loading` | State selector maintained by the control; use it in styles to customize that state. |
| `Card:media-bottom` | State selector maintained by the control; use it in styles to customize that state. |
| `Card:media-left` | State selector maintained by the control; use it in styles to customize that state. |
| `Card:media-right` | State selector maintained by the control; use it in styles to customize that state. |
| `Card:media-top` | State selector maintained by the control; use it in styles to customize that state. |
| `Card:outlined` | State selector maintained by the control; use it in styles to customize that state. |
| `Card:pointer` | State selector maintained by the control; use it in styles to customize that state. |
| `Card:selectable` | State selector maintained by the control; use it in styles to customize that state. |
| `Card:selected` | State selector maintained by the control; use it in styles to customize that state. |
| `Card:touch` | State selector maintained by the control; use it in styles to customize that state. |
| `Card:width-compact` | State selector maintained by the control; use it in styles to customize that state. |
| `Card:width-expanded` | State selector maintained by the control; use it in styles to customize that state. |
| `Card:width-medium` | State selector maintained by the control; use it in styles to customize that state. |
