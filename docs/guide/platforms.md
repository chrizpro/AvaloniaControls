# Platforms

This library targets **desktop first and mobile second**. The browser is a third thing, and it is
worth being precise about what it is, because the honest answer changes how you should use it.

The library is one assembly. It references only the core `Avalonia` package — no `Avalonia.Desktop`,
no `Avalonia.Browser` — which is what lets the same binary load on every target without a
platform-specific variant. The API surface is identical everywhere. What differs is behaviour at the
edges, and those differences are called out in a **Platform notes** section on each component page.

## Desktop

Windows, macOS and Linux, through `Avalonia.Desktop`. This is the target with the fullest input
model: hover, right-click, keyboard focus rings, and a real pointer.

Everything here was designed on desktop first, so nothing is degraded.

## Mobile

Android and iOS. A desktop layout dropped onto a phone is not a mobile app, so the controls adapt —
but they adapt on **window width and input modality**, not on the operating system. A snapped
desktop window, a Windows tablet held in the hand, and a phone all present the same problem, and a
control that switches on `OperatingSystem.IsAndroid()` gets two of the three wrong.

[The adaptive axis](/guide/adaptive) is its own page, because it is the mechanism you will reach for
when you build controls of your own on top of these.

<Figure
  src="/snapshots/mobile-compact-light.png"
  dark="/snapshots/mobile-compact-dark.png"
  alt="A phone-width screen: a card with compact padding, a full-width dropdown, and two full-width buttons at the touch-target height"
  :width="390" />

## Web

WebAssembly, through `Avalonia.Browser`. Two things to be clear about.

**It is not a web framework, and it is not trying to be.** An Avalonia application renders to a
`<canvas>` with Skia, which means the browser cannot see inside it: text is not selectable, `Ctrl+F`
does not find it, screen readers get nothing from the DOM, and search engines index nothing. If you
are building a web application in C#, **Blazor is the right tool** and this library is not for that
job.

**What it is good for is shipping the desktop app to people who will not install one.** The
WebAssembly build is not a web port of these controls; it is the same desktop application, compiled
differently. That is a genuinely useful thing — and it is exactly what the playgrounds on this site
are.

::: tip The playground is the desktop app
The playground embedded on each component page is the same project you run with
`dotnet run --project AvaloniaControls.Desktop` — same AXAML, same controls, same renderer, compiled
to WebAssembly. It is not a web reimplementation, so what you click here is what you get on the
desktop.
:::

### Trying the mobile layout

Each playground has a device picker. Choosing **Phone** or **Tablet** reloads the frame with
`?platform=mobile`, which forces the adaptive axis to compact and touch — so the frame runs the
mobile code path rather than a narrow desktop one.

What the frame reproduces faithfully: layout at real device dimensions, touch-target sizing, compact
density, and the `Dropdown` opening a sheet instead of a popup.

What it cannot: your mouse still fires hover states that a finger never would, there is no system
keyboard pushing the layout up, there are no safe-area insets around a notch, and scroll physics are
Avalonia's rather than the platform's. For those, run the real heads.

## Verifying a change on every target

The test suite renders both theme variants headlessly, so a control theme can be reviewed without
launching anything:

```sh
dotnet test
```

Figures land in `docs/public/snapshots`, review images in `artifacts/snapshots`. Beyond that:

```sh
dotnet run --project AvaloniaControls.Desktop   # desktop
dotnet run --project AvaloniaControls.Browser   # WebAssembly, served locally
```

The Android and iOS heads build the same shared project and are worth a run before a release,
particularly for the four things the device frame cannot show.
