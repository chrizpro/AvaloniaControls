---
title: Introducing AvaloniaControls.Kit 0.1
date: 2026-09-30
description: What the first release contains, what it is built on, and what it deliberately leaves out.
tags: [Release]
---

# Introducing AvaloniaControls.Kit 0.1

AvaloniaControls.Kit is a control library for Avalonia 11.3 on .NET 10. 0.1.0 is the first version, so
this post is the overview: what is in it, how it is put together, and where it stops.

::: info Not published yet
`Version` is `0.1.0` in the repository; the package is made by pushing a `v0.1.0` tag. See the
[release notes](/releases/0.1.0) for the current status.
:::

## What is in it

The [component catalogue](/components/) has **73 guides**: form fields and pickers, navigation and
mobile patterns, feedback, lists and data, charts, and a [data grid](/components/data-grid) with
sorting, filtering, paging and selection. Each guide has figures drawn by the real control, a live
playground, and the API for that control.

On top of the controls:

- **[Validation](/validation/)** — rules on any form control, four interaction modes, async rules,
  and a `Form` that submits only when everything passes.
- **[Theming](/guide/theming)** — design tokens for colour, spacing, radii, type and motion, in light
  and dark.
- **[Adaptive behaviour](/guide/adaptive)** — layout and touch targets follow window width and the
  last input device ([why](/blog/width-not-os)).

## How it's put together

- **One assembly.** The library references only the core `Avalonia` package, so the same binary loads
  on desktop, Android, iOS and WebAssembly.
- **No literal colours in templates.** Every colour resolves through a named token.
- **Derive from the framework** where it already has the hard part ([why](/blog/derive-dont-rewrite)).
- **Every figure is rendered by the test suite** from the real control, in both themes
  ([what that found](/blog/figures-found-the-bugs)).

## What it leaves out

Stated plainly on the [roadmap](/releases/roadmap): the rich text editor is a markdown editor
([why](/blog/markdown-not-wysiwyg)); the markdown preview is a subset; not every control has every
API layer yet ([why](/blog/api-shape)).

## Trying it

Add the package and `KitTheme`, then follow [Getting started](/guide/getting-started). The
[playground](/playground/index.html) runs the library itself, compiled to WebAssembly.
