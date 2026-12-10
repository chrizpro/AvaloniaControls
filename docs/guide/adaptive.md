# The adaptive axis

Every control in this library that behaves differently on a phone switches on two values, and
neither of them is the operating system.

| | What it measures | Where it comes from |
| --- | --- | --- |
| `FormFactor` | How much horizontal room the control has | The width of the window it is in |
| `InputMode` | What the person is driving the app with | The type of the last pointer event |

## Why not the operating system

`OperatingSystem.IsAndroid()` is the obvious thing to reach for, and it is wrong in more cases than
it is right:

- A **desktop window snapped to half a screen** is 700px wide and wants the compact layout. It is
  not Android.
- A **Windows tablet** held in two hands wants 44px targets and no hover affordances. It is not iOS.
- A **WebAssembly build** reports its platform as the browser, whatever size the frame is. That
  includes this site's own playground — a device frame keyed off the OS would show a squashed
  desktop layout and call it a phone.

Window width and input modality get all three right, and they are what the control actually cares
about. Nothing in this library asks which OS it is running on.

## Form factor

| Value | Window width | Typical |
| --- | --- | --- |
| `Compact` | ≤ 600px | Phones, snapped windows, narrow frames |
| `Medium` | 601–1024px | Tablets in portrait, half-screen windows |
| `Expanded` | > 1024px | Desktop windows. The default when there is nothing to measure |

The breakpoints are `KitAdaptive.CompactMaxWidth` and `KitAdaptive.MediumMaxWidth`. Set them before
the first control is created; changing them later does not re-notify.

Each control carries the current value as a pseudo-class — `:width-compact`, `:width-medium`,
`:width-expanded` — so your own styles can select on it:

```xml
<Style Selector="kit|Card:width-compact">
    <Setter Property="Margin" Value="0,8" />
</Style>
```

## Input mode

`InputMode` is `Pointer` or `Touch`, tracked **per window** from the last pointer event. A press
from a finger switches it to `Touch`; a mouse move with no button down switches it back. A
touchscreen laptop is both, and which one matters is whichever was used last — so this is a live
value, not a capability check made at startup.

Two things hang off it, and they are the two that matter most:

**Hover stops being an affordance.** Every hover style in this library is gated on `:pointer`, so on
touch it simply does not apply. This is not cosmetic: a hover state that never fires on the device
it was meant for is an affordance you think you have and do not.

**Targets clear the touch floor.** `:touch` raises every interactive control to
`KitTouchTargetMin` (44px), overriding the size ramp. A `Size="Small"` button in a dense toolbar is
correct with a mouse and unusable with a thumb; when the input is a thumb, the floor wins.

```xml
<!-- Your own control, following the same rule -->
<Style Selector="Button:pointer:pointerover">
    <Setter Property="Background" Value="{DynamicResource KitBrushHover}" />
</Style>
```

## Forcing either value

`KitAdaptive.FormFactor` and `KitAdaptive.InputMode` are **inherited attached properties**. Set
either on a window, a page or a panel and every Kit control beneath it follows.

```xml
<Border kit:KitAdaptive.FormFactor="Compact"
        kit:KitAdaptive.InputMode="Touch">
    <!-- everything in here lays out as if it were on a phone -->
</Border>
```

```csharp
KitAdaptive.SetFormFactor(root, FormFactor.Compact);
KitAdaptive.SetInputMode(root, InputMode.Touch);
```

This is not a testing hook bolted on the side — it is how the device frame on this site works, and
how the mobile figures in these pages are rendered. There is one code path, and forcing the axis is
part of it.

Setting the property to `null` returns that value to being measured.

## What adapts today

| Control | Compact | Touch |
| --- | --- | --- |
| `Button` | Roomier padding, since vertical space is what a single column has | 44px floor; hover styles off |
| `Card` | `KitCardPaddingCompact` and a smaller radius | Border carries the interactive affordance hover can't |
| `Dropdown` | Stretches to the available width; opens a [Sheet](/components/dropdown#choosing-on-a-phone) instead of a popup | 44px floor; hover styles off |

## Building your own on top

If you add controls to an application that uses this library, hold to the same three rules:

1. **Never make hover the only signal.** Pair it with a border, a fill, a focus ring — something a
   finger can see.
2. **Gate hover styles on `:pointer`.** The pseudo-class is on every Kit control; put the same rule
   on yours by reading `KitAdaptive.ResolveInputMode(this)`.
3. **Switch on width, not on OS.** If you find yourself writing `#if ANDROID` in a view, the thing
   you actually mean is almost always `Compact`.
