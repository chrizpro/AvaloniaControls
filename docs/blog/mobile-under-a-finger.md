---
title: Gestures that don't steal the tap
date: 2026-09-27
description: How swipes, the back gesture and the sheet handle are written so that a button inside a swipeable page is still a button.
tags: [Mobile, Input]
---

# Gestures that don't steal the tap

A swipe is a pointer press, some movement, and a release. A tap is a pointer press and a release.
They start identically, and a page that can be swiped usually contains things that can be tapped. Most
of the work in the mobile controls is deciding, late enough, which of the two is happening.

## Capture late

`Tabs` and `Pager` swipe between pages. Both use one small watcher that listens for the pointer on the
whole control, including events a child has already handled, and does nothing until the drag has
clearly become a swipe:

- it must travel **more than 16px** horizontally, and
- that horizontal travel must be **at least 1.5×** the vertical travel.

Only then does it capture the pointer. Until that moment a button inside the page gets an ordinary
press, and a list inside the page scrolls vertically as usual, because a mostly-vertical drag never
qualifies. On release, the page changes only if the drag travelled **at least 56px**; a shorter swipe
springs back. Dragging left brings the next page in.

Capturing takes the pointer from whatever held it, such as a pressed button, and that button reports
losing it. The report bubbles through the watcher, so it only ends a swipe when the *owner itself*
lost its capture. Without that check, the swipe cancelled itself the instant it began.

## Capture early, where you own the handle

The sheet's drag handle is the opposite case. Nothing inside a handle can be tapped, so `Sheet` uses
a different tracker that captures on **press**. Two behaviours for two situations is the point: the
rule is to capture as late as is correct, and for a handle that is immediately.

## Back

`NavigationStack` handles back in three ways, all routed through `Pop()`: the platform's back request
(Android's gesture or button), the browser-back key, and `Alt+Left` on a desktop. It claims the
platform request **only when `Pop()` succeeds**. At the root the request is left unhandled, so the
platform's own behaviour (leaving the app, or the browser going back) still happens. A back button you
bind yourself uses `BackCommand`, which disables itself on the root page.

## What it doesn't do

There is no velocity or fling: a drag either travels far enough or it doesn't. There is no interactive
edge-swipe back with the previous page following the finger; the transition plays after the decision.
Both would be a larger piece of work, and neither is claimed.

*See [Tabs](/components/tabs), [Navigation stack](/components/navigation-stack) and [Sheet](/components/sheet).*
