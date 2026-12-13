---
title: Width and input, never the operating system
date: 2026-09-27
description: Why no control in the library asks which OS it is on, what it measures instead, and how forcing the answer made the documentation's phone frame honest.
tags: [Design, Mobile]
---

# Width and input, never the operating system

`OperatingSystem.IsAndroid()` is the obvious thing to reach for when a control should behave
differently on a phone. It is wrong in more cases than it is right. This library never calls it.

## Three counterexamples

- A **desktop window snapped to half a screen** is 700px wide and wants the compact layout. It is not
  Android.
- A **Windows tablet** held in two hands wants 44px targets and no hover affordances. It is not iOS.
- A **WebAssembly build** reports its platform as *the browser*, however narrow the frame is. That
  includes this site's own playground: a device frame keyed off the OS would show a squashed desktop
  layout and call it a phone.

An OS check gets two of those three wrong. What the control cares about is not the platform; it is how
much room it has, and what is pointing at it.

## The two values

Every adaptive control switches on two things:

| | Measures | From |
| --- | --- | --- |
| `FormFactor` | how much horizontal room there is | the window's width: `Compact` ≤ 600px, `Medium` up to 1024px, `Expanded` above |
| `InputMode` | what is driving the app | the type of the last pointer event: `Pointer` or `Touch` |

They are **independent**, and that is the point. A phone is compact and touch. A snapped desktop window
is compact and pointer. A tablet in landscape is expanded and touch. Three different situations; each
gets the right answer from two small facts.

`InputMode` is tracked from the *last* event, per window, so a touchscreen laptop is whichever you used
most recently. It is a live value, not a capability check made at startup.

## Two things that hang off it

Both matter more than they sound.

**Hover stops being an affordance.** Every hover style in the library is gated on a `:pointer`
pseudo-class, so on touch it never applies. This is not cosmetic. A hover state that never fires on the
device it was meant for is an affordance you *think* you have and do not. Gating it out makes the
absence explicit, and means a tap does not leave a hover state stuck on.

**Targets clear the touch floor.** The `:touch` class raises every interactive control to 44px,
overriding the size ramp — the number that satisfies both Apple's and Google's published guidance. A
`Small` button is correct with a mouse and unusable with a thumb; when the input is a thumb, the floor
wins. The slider's *knob itself* grows, from 18px to 26px, rather than an invisible box growing behind
a small knob: enlarging the visible thing is honest where enlarging only the hit area is not.

## Forcing the answer

Both values are **inherited attached properties**. Set either on a window, a panel, or a test, and
everything beneath follows:

```xml
<Border kit:KitAdaptive.FormFactor="Compact" kit:KitAdaptive.InputMode="Touch">
    <!-- everything in here lays out as if it were on a phone -->
</Border>
```

That looks like a testing convenience. It is the reason the documentation can show a phone honestly.

The device frames on this site run the real controls inside an iframe, at a phone's logical size, with
`?platform=mobile` forcing the touch path on. A WebAssembly page cannot tell it is on a phone, so
nothing else could make the frame do what a phone does. And because forcing is the *same code path* the
real detection feeds — not a second mode used only for demonstration — what the frame shows is what a
phone will run.

The same mechanism renders the mobile figures. There is one code path, and forcing the axis is part of
it.

## What it costs

The honest costs are two.

- **Controls have to be written to the axis.** Each adaptive control wires up a small watcher that
  re-evaluates when the window resizes and when the input mode changes, and publishes the result as
  pseudo-classes. It is composed into each control rather than inherited, because the controls extend
  several different Avalonia base types and there is no common base to put it on.
- **It cannot see what the operating system alone knows.** The axis does not know about a notch, a
  home indicator or a screen keyboard, and the library does not yet inset itself for them. That is
  the next piece of platform work, and it is the one thing the device frames cannot show the absence of.

*Read [The adaptive axis](/guide/adaptive) and [Platforms](/guide/platforms).*
