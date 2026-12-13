---
title: Drawing every control on its own found the bugs nobody was looking at
date: 2026-09-30
description: The documentation figures used to be screenshots of a playground page. Replacing them with one image per component showed what nobody had been looking at.
tags: [Documentation, Testing, Fixes]
---

# Drawing every control on its own found the bugs nobody was looking at

The library's second rule, after "no literal color in a template", is that *every figure on the
documentation site is a frame the real controls painted*. Not a mockup, not a screenshot someone took
once: an image the test suite renders, in both themes, on every run. A figure cannot show something the
library no longer does.

That rule holds. What it did not guarantee was that anyone was **looking** at the figures.

## The old figures

Most figures were rendered from the playground pages — the same views that power the live examples.
A playground page is built for trying a control: it has the control, a panel of switches and sliders to
drive it, and sometimes its neighbors. Photographing that is faithful, and it is a poor way to see the
control. The alert page's image also contained a rating and an avatar. The check box page's image
contained radio buttons. The chart images carried a "Display" options panel taller than the chart.

The request was simple: *no image should contain a different component*. Let each image serve the page
it is on, with examples of that component.

## What it took

A new test class, `DocsFigures`, composes each figure in code from the component alone: a few labeled
examples, in the configurations the page talks about, with nothing else on screen. Two details made
it practical:

- **Measure, then render.** Every figure is laid out once to find its height, then rendered at exactly
  that height, so none carries a band of empty page beneath it.
- **Review as a contact sheet.** Each batch of new figures was stacked into one tall image and *looked
  at*. That step is the whole point. Reading the XAML would have found none of what follows.

## What turned up

| What was wrong | The cause |
| --- | --- |
| Every chart was the same blue, in both themes | The chart looked its brushes up with `TryGetResource`, which checks only the control's own resources. The theme tokens were never found, so every chart drew in the hard-coded fallback color. `TryFindResource` walks the tree. |
| `Rating` drew no stars | The stars were a font glyph, `★`, with a brush read once. Where the glyph was not in the font there was nothing to see, and a theme change would not have repainted them anyway. They are now drawn paths whose fill is bound to the theme. |
| A checkmark spilled out of small check boxes | A fixed path designed for an 18px box, in a 14px one. |
| The snackbar action was unreadable | It was an unstyled framework `Button`: dark text on a dark surface. |
| `TopAppBar` left a gap beside a plain title | It reserved the navigation column whether or not there was navigation. |
| Eight controls rendered as plain text | The list and feedback theme file was never merged into `KitTheme`. `ListItem`, `SettingsRow` (since merged into `ListItem`), `Divider`, `Badge`, `Progress`, `Alert`, `Dialog` and `Tooltip` had no control theme outside their own tests. |
| A `Badge` in a row stretched to the row's height | The template set no alignment, so beside tall content it filled the height instead of staying a pill. |
| `OtpField.HasError` did nothing | The error style lived on the control, and lost to the cells' own styles on the `ItemsControl` inside it. |

Separately, reading the progress bar's theme to write its documentation showed it bound its fill width
to `Value`, so a value of 50 meant fifty pixels, not half the bar.

## Why they survived

None of these were hidden. Each was visible in the old figures, if you knew what the control was meant
to look like — a rating with no stars is hard to miss in a picture of a rating. But the old picture
was of a *page*, and a rating on a busy page is one of a dozen things competing for attention. The
chart posters were the right shape and the wrong color, and a chart in a blue nobody chose still looks
like a chart.

Giving each control a figure of its own removes the competition. When the only thing in the image is
the thing, a gap where the stars should be is the first thing you see.

## What changed in the process

The fixes are in the repository, with a regression test for the ones a test can pin down:

- A chart's series brush must be the theme's primary brush, not the fallback.
- A rating of five has five stars, each with a fill, and the filled and unfilled fills differ.
- A badge in a tall row is not tall.
- A progress bar's fill is a proportion of its track.

The figure code is also the answer to a standing question. When someone asks whether a control "looks
right in dark mode", there is a rendered image of it in dark mode, on its own page, produced by the same
run that proved it works.

## The lesson, narrowly

Tests that assert on behavior and images that show appearance are checking different things, and a
control can pass every test and still be wrong to look at. The rule "figures are rendered from the real
control" protects you from lying with a picture. It does not protect you from not looking at it.

The fix for *that* is a habit rather than a feature: render the thing on its own, in both themes, and
look.

*Related: [what 0.1.0 contains](/blog/introducing-0-1), and the full list of fixes in the
[release notes](/releases/0.1.0#fixed-during-development).*
