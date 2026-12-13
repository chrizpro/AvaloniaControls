# Sheet

## Overview

A panel that rises from the bottom edge over a scrim. You dismiss it by **dragging it down**,
tapping outside it, or pressing Escape.

## Examples

```xml
<Panel>
    <local:PageContent />

    <kit:Sheet IsOpen="{Binding IsFilterOpen}" Title="Filters">
        <StackPanel Spacing="10">
            <kit:Dropdown Label="Region" ItemsSource="{Binding Regions}" />
            <kit:Slider Label="Minimum score" ShowValue="True" ValueSuffix="%" />
            <kit:Button Content="Apply" IsFullWidth="True" Command="{Binding ApplyCommand}" />
        </StackPanel>
    </kit:Sheet>
</Panel>
```

This is the first control in the library that is **mobile-first rather than adaptive**. Everything
else here changes shape on a phone; a sheet only makes sense on one. It is also the first control
whose primary interaction is a continuous gesture rather than a click — which is the thing that
actually separates mobile controls from desktop ones.

::: tip Every example on this page is the real control
The still images are frames rendered by the test suite from the actual controls. Press **Try it** on
any of them and the same controls start running in place — and the drag works with your mouse, on
purpose. See [Dragging](#dragging).
:::

### Anatomy

A sheet is a `ContentControl`: whatever you put inside it is the sheet's body, scrolling on its own
if it is taller than the panel. The grab handle and the title come from the control.

<Example
  example="sheet-basics"
  poster="/snapshots/fig-sheet-anatomy-light.png"
  posterDark="/snapshots/fig-sheet-anatomy-dark.png"
  :height="620"
  caption="Open it, then drag the handle down to close it. Watch the counter — a drag, a tap on the scrim and Escape all arrive the same way." />

`IsOpen` binds **two-way**. That is the whole state model: a drag that dismisses the sheet writes
`false` back to your view model, so you never have to reconcile "the sheet closed itself" with
"I closed the sheet". There is a `Closed` event too, but you rarely need it.

`Title` matters more than it looks. A sheet covers the control that explained it — the button you
tapped is now behind a scrim — so it has to say what is being decided.

`IsDismissable="False"` turns off all three exits at once, for a sheet that must be answered rather
than escaped. Give it a button that closes it, or you have built a trap: `Close()` still works from
code and ignores the flag, because the owner asking is not the same as the person guessing.

### Where to put one

**A sheet fills its own parent.** Put it as the last child of a `Panel` or `Grid` wrapping the page —
not nested inside the content it covers, and not inside a `ScrollViewer`, where it would scroll away
with the page.

It deliberately does *not* move itself into the window's overlay layer. Doing that means pulling the
control out of the tree you declared it in, which severs the `DataContext` it inherits and every
binding that depends on it. The one sheet in this library that *does* live in the overlay layer —
the one [`Dropdown`](/components/dropdown#choosing-on-a-phone) opens — is built in code and has no
bindings to lose.

### Detents

`Detent` sets how tall the sheet rests.

<Example
  example="sheet-detents"
  poster="/snapshots/sheet-detents-light.png"
  posterDark="/snapshots/sheet-detents-dark.png"
  :height="620" />

| Value | Height |
| --- | --- |
| `Content` | As tall as its content, capped so the page stays visible above it. The default. |
| `Half` | Half the available height. |
| `Large` | 92% — not 100%, because a sheet that reaches the top edge stops reading as a sheet and starts reading as a page that failed to navigate. |

Half and Large are fractions of the space the sheet has, not fixed pixel heights: a half-height sheet
on a 640pt tablet and on a 390pt phone are different numbers and the same idea.

### Dragging

Drag the handle down and the sheet follows your finger one-to-one. Let go and it either springs back
or leaves, depending on two things: how far down it got (**35%** of its own height) and how fast it
was moving (a downward **fling** dismisses however short the drag was).

Dragging *up* is resisted rather than followed — there is nowhere above the resting position to go,
and letting the panel leave a gap under the bottom edge would just look broken.

Three decisions worth knowing about:

**Only the handle drags.** The content below it scrolls independently. Deciding mid-gesture whether
a downward drag over a scrollable list means "scroll the list" or "close the sheet" needs a gesture
layer that can arbitrate between the two, and this control does not pretend to have one. The whole
top strip is the drag target, not just the 36×4 pill — that pill is a signal, not a touch target.

**The gesture is pointer-agnostic.** A mouse drag, a trackpad drag and a finger are treated
identically. That is right for a touchscreen laptop, and it is what keeps the examples on this page
honest: the device frame drives the app with a mouse, so a gesture that only worked with a finger
would make every demo here a lie.

**Opening and dragging move the panel differently.** Opening animates a margin; dragging uses a
render transform. They have to differ — a transform moves the panel without telling the layout
system, so a list inside it would compute an empty viewport while off screen and realize a single
row. Dragging happens while the panel is on screen and already realized, so a transform is safe
there, and it is the only option left: a margin written from code becomes a local value and would
permanently outrank the style that animates the sheet open.

### Lifecycle and close reasons

`Open()` and `Close()` preserve an `IsOpen` binding and use the same transition path as direct state
changes. `Opening` and `Closing` can cancel that path. `ClosedDetailed` distinguishes application
code, Escape, a scrim press, and a drag through `SheetCloseReason`; this is useful when analytics or
cleanup depends on how the sheet ended. Derived sheets can override the matching `On…` hooks.

## Usage notes

### Accessibility

A gesture-only control is unreachable for anyone not making the gesture, so every way out of a sheet
has a non-gesture equivalent:

- **Escape** closes it
- The sheet takes focus when it opens, so the keyboard lands inside it rather than behind it
- The scrim is a tap target as well as a dimmer

If you set `IsDismissable="False"`, you have removed all three and taken on the job of providing a
close button yourself.

### Not in this version

**Multiple detents on one sheet** — dragging between a half stop and a large stop, rather than only
between "open" and "gone". `Detent` is a resting height today, not a set of stops.

**Swipe-to-dismiss from anywhere in the content**, for the arbitration reason above.

### Platform notes

<div class="kit-platforms">
  <div class="kit-platform">
    <span class="kit-platform__name">Desktop</span>
    <span>A sheet works, and the drag works with a mouse, but it is rarely the right pattern at desktop width — a dialog or a side panel usually is. It is here because the library is one assembly and a control that breaks off its intended platform is worse than one that merely looks unusual there.</span>
  </div>
  <div class="kit-platform">
    <span class="kit-platform__name">Mobile</span>
    <span>What it was built for. The panel does not yet inset itself for the home indicator or a notch — safe-area insets are the next piece of platform work, and the device frame in these examples cannot show their absence.</span>
  </div>
</div>

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Content` | `object?` | `null` | Inherited from ContentControl. Scrolls on its own when taller than the panel. |
| `Detent` | [`SheetDetent`](/csharp/sheet-detent) | `Content` | Content, Half or Large — how tall it rests. |
| `FinalFocusControl` | `Control?` | `null` | Optional focus target when the surface closes. |
| `InitialFocusControl` | `Control?` | `null` | Optional first focus target inside the open surface. |
| `IsDismissable` | `bool` | `true` | Whether the scrim, a downward drag and Escape all close it. |
| `IsOpen` | `bool` | `false` | Whether the sheet is up. Binds two-way, so a drag that dismisses it writes false back. |
| `RestoreFocus` | `bool` | `true` | Returns focus to the trigger or FinalFocusControl when closed. |
| `ShowHandle` | `bool` | `true` | The grab handle. It is the drag affordance, so hide it only with reason. |
| `Title` | `string?` | `null` | Caption above the content. |
| `TrapFocus` | `bool` | `true` | Cycles Tab and Shift+Tab within the open surface. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Close(SheetCloseReason reason = Programmatic)` | `bool` | Requests closing with a reason, whatever IsDismissable says. |
| `Open()` | `bool` | Requests opening and reports whether it committed. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `Closed` | `EventArgs` | The sheet finished sliding away. |
| `Opened` | `EventArgs` | The sheet reached its open state. |
| `Opening` | `CancelEventArgs` | Run before state commits. Closing includes a SheetCloseReason. |
| `Closing` | [`SheetClosingEventArgs`](/csharp/sheet-closing-event-args) | Run before state commits. Closing includes a SheetCloseReason. |
| `ClosedDetailed` | [`SheetClosedEventArgs`](/csharp/sheet-closed-event-args) | The sheet finished closing, including its reason. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|Sheet`. Entries written as `Sheet:state` are selector forms: append the pseudo-class to the type selector, such as `kit|Sheet:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `KitBrushScrim` | The dimmer over the page. |
| `KitBrushPopupBackground` / `PopupBorder` | The panel. |
| `KitBrushOutlineStrong` | The grab handle. |
| `KitShadow4` | The panel's lift. |
| `Sheet` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBrushForeground` | Foreground brush from the active theme. |
| `KitBrushPopupBorder` | Popup Border brush from the active theme. |
| `KitBrushPrimary` | Primary brush from the active theme. |
| `KitFontSizeLg` | Font Size Lg theme metric. |
| `KitRadiusPill` | Radius Pill theme metric. |
| `KitSheetTheme` | ControlTheme resource used by this component. |
| `Sheet:detent-content` | State selector maintained by the control; use it in styles to customize that state. |
| `Sheet:detent-half` | State selector maintained by the control; use it in styles to customize that state. |
| `Sheet:detent-large` | State selector maintained by the control; use it in styles to customize that state. |
| `Sheet:dragging` | State selector maintained by the control; use it in styles to customize that state. |
| `Sheet:has-title` | State selector maintained by the control; use it in styles to customize that state. |
| `Sheet:open` | State selector maintained by the control; use it in styles to customize that state. |
