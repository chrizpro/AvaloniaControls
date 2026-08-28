# Card

A surface that groups related content. Header, media, body, expandable region, footer and action
slots; three surface treatments with an elevation ramp; and click, selection, loading, busy and
empty states.

Every slot is optional and the layout closes up around whatever is left, so the same control covers
a plain padded surface at one end and a media-and-actions tile at the other.

```xml
<kit:Card Title="Quarterly report" Subtitle="Updated 2 minutes ago">
    <TextBlock Text="Revenue is up 12% on the previous quarter." TextWrapping="Wrap" />
</kit:Card>
```

<Playground control="card" :height="680" poster="/snapshots/cards-surfaces-light.png" posterDark="/snapshots/cards-surfaces-dark.png" />

## Surfaces

<Figure
  src="/snapshots/cards-surfaces-light.png"
  dark="/snapshots/cards-surfaces-dark.png"
  alt="Elevated, outlined and filled cards, with actions, selection and empty states" />

| Variant | Treatment |
| --- | --- |
| `Elevated` | Raised surface with a drop shadow from `Elevation` (0–4). The default. |
| `Outlined` | Flat surface with a hairline border and no shadow. |
| `Filled` | Tinted surface with neither border nor shadow. |

In dark mode the raised surface is *lighter* than the page rather than relying on the shadow, which
is nearly invisible against a near-black background.

## Loading, busy and empty

<Figure
  src="/snapshots/cards-states-light.png"
  dark="/snapshots/cards-states-dark.png"
  alt="A loading skeleton card, a busy card with a scrim, and an expanded card" />

These look similar and mean different things.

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

## Interaction

`IsClickable` makes the whole surface activatable: it becomes a tab stop, responds to Enter and
Space, raises `Click` and runs `Command`. `IsSelectable` makes activation toggle `IsSelected`, which
draws a selection ring. The two combine.

A card that is neither is not a tab stop and shows no interactive affordance, which is the default.

Two details worth knowing, because they are the ones that usually go wrong:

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

## Expanding

`IsExpandable` puts a chevron in the header that reveals `ExpandedContent` over
`KitDurationNormal`. `IsExpanded` binds two-way and raises `Expanded` and `Collapsed`.

The region is measured and animated to its content height, then released back to auto so it keeps
tracking content that changes size afterwards.

## Media

Media bleeds to the card's edges rather than sitting inside the padding, and docks on any side.
`MediaSize` sets the height for `Top`/`Bottom` and the width for `Left`/`Right`; leave it unset to
let the media size itself.

```xml
<kit:Card Title="Sales by region" MediaPlacement="Left" MediaSize="88">
    <kit:Card.Media>
        <Image Source="{Binding Thumbnail}" Stretch="UniformToFill" />
    </kit:Card.Media>
    <TextBlock Text="Up 12% quarter on quarter." TextWrapping="Wrap" />
</kit:Card>
```

## Platform notes

<div class="kit-platforms">
  <div class="kit-platform">
    <span class="kit-platform__name">Desktop</span>
    <span>A clickable elevated card lifts a shadow step on hover and settles on press. The focus ring and selection ring are drawn outside the surface so they read on every variant.</span>
  </div>
  <div class="kit-platform">
    <span class="kit-platform__name">Mobile</span>
    <span>The hover lift does not exist on touch, so a clickable card still carries its pointer affordance elsewhere — do not rely on hover alone to signal that a card is tappable. Keep action-strip buttons at <code>Size="Small"</code> or larger and give the strip room.</span>
  </div>
  <div class="kit-platform">
    <span class="kit-platform__name">Web</span>
    <span>The skeleton shimmer and the expand transition are real animations rather than the static frames in the figures above — run the playground to see them.</span>
  </div>
</div>

## API

<Api :rows="[
  { name: 'Variant', type: 'CardVariant', default: 'Elevated', summary: 'Elevated, Outlined or Filled.' },
  { name: 'Elevation', type: 'int', default: '1', summary: 'Shadow depth 0-4, clamped. Elevated variant only.' },
  { name: 'Title / Subtitle', type: 'string?', default: 'null', summary: 'Header shorthand. Ignored when Header is set.' },
  { name: 'Icon / IconTemplate', type: 'object?', default: 'null', summary: 'Leading header adornment.' },
  { name: 'Header / HeaderTemplate', type: 'object?', default: 'null', summary: 'Arbitrary header content, replacing the title and subtitle shorthand.' },
  { name: 'Media / MediaTemplate', type: 'object?', default: 'null', summary: 'Edge-to-edge media slot.' },
  { name: 'MediaPlacement', type: 'CardMediaPlacement', default: 'Top', summary: 'Top, Left, Right or Bottom.' },
  { name: 'MediaSize', type: 'double', default: 'NaN', summary: 'Height for top/bottom media, width for left/right. Unset lets the media size itself.' },
  { name: 'Footer / FooterTemplate', type: 'object?', default: 'null', summary: 'Content below the body, under a divider.' },
  { name: 'Actions', type: 'object?', default: 'null', summary: 'The action strip.' },
  { name: 'ActionsAlignment', type: 'CardActionsAlignment', default: 'End', summary: 'Start, Center, End or Stretch.' },
  { name: 'IsClickable', type: 'bool', default: 'false', summary: 'Makes the surface activatable and a tab stop; raises Click and runs Command.' },
  { name: 'Command / CommandParameter', type: 'ICommand?', default: 'null', summary: 'Run on activation when IsClickable is set.' },
  { name: 'IsSelectable', type: 'bool', default: 'false', summary: 'Activation toggles IsSelected.' },
  { name: 'IsSelected', type: 'bool', default: 'false', summary: 'Draws a selection ring. Binds two-way.' },
  { name: 'IsExpandable', type: 'bool', default: 'false', summary: 'Adds a chevron to the header.' },
  { name: 'IsExpanded', type: 'bool', default: 'false', summary: 'Whether the expandable region is open. Binds two-way; raises Expanded and Collapsed.' },
  { name: 'ExpandedContent', type: 'object?', default: 'null', summary: 'Content revealed when expanded.' },
  { name: 'IsLoading', type: 'bool', default: 'false', summary: 'Replaces the slots with a skeleton shaped like them.' },
  { name: 'IsBusy / BusyContent', type: 'bool', default: 'false', summary: 'Scrim and progress ring over live content; blocks activation.' },
  { name: 'EmptyContent', type: 'object?', default: 'null', summary: 'Shown when Content is null and the card is not loading.' },
]" />
