# Platforms

The library is one assembly. It references only the core `Avalonia` package — no `Avalonia.Desktop`,
no `Avalonia.Browser` — which is what lets the same binary load on every target without a
platform-specific variant.

That means the API surface is identical everywhere. What differs is behaviour at the edges, and
those differences are called out in a **Platform notes** section on each component page rather than
split across separate sites.

## Desktop

Windows, macOS and Linux, through `Avalonia.Desktop`. This is the target with the fullest input
model: hover, right-click, keyboard focus rings, and a real pointer.

Everything in this library was designed here first, so nothing is degraded.

## Mobile

Android and iOS. Two things to watch:

**Touch targets.** `Size="Large"` produces a 46px control, the only size in the ramp that clears the
44px floor both platforms recommend. Use it for primary actions.

**Hover is not an affordance.** Every interactive control in this library carries a second signal —
a border, a fill, a cursor on desktop, a focus ring — so nothing becomes invisible on touch. If you
build your own controls on these tokens, hold to the same rule.

## Web

WebAssembly, through `Avalonia.Browser`. The application renders to a `<canvas>` with Skia, which
has one consequence worth knowing about up front: **the browser cannot see inside it.** Text is not
selectable by the browser, `Ctrl+F` does not find it, and search engines index nothing.

That is why this site is static HTML with embedded playgrounds rather than one large Avalonia app.
The prose and API tables are documents; only the interactive parts need to be a canvas.

::: tip The playground is the desktop app
The playground embedded on each component page is the same project you run with
`dotnet run --project AvaloniaControls.Desktop` — same AXAML, same controls, same renderer, compiled
to WebAssembly. It is not a web reimplementation of the controls, so what you click here is what you
get on the desktop.
:::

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
particularly for touch targets and anything that leans on hover.
