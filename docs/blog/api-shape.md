---
title: Giving a control an API, not just properties
date: 2026-09-30
description: Properties, methods, events, templates and hooks — what each is for, why some controls deliberately have no methods, and what the depth pass changed.
tags: [Design, API]
---

# Giving a control an API, not just properties

A first pass at a control library produces controls with properties: `Text`, `IsEnabled`,
`Variant`. They look good in XAML, and the moment an application needs to *do* something with one —
open it, close it, commit it, ask it whether it is allowed to — there is nothing to call.

The depth pass was about that gap. The result is written down as five layers.

## The five layers

| Layer | Answers | Example |
| --- | --- | --- |
| **Properties** | what is the state? | `IsOpen`, `SelectedItem`, `Detent` |
| **Methods** | do something now | `Sheet.Close()`, `Form.Reset()` |
| **Events** | something happened, or may I? | a cancellable `Closing` before `Closed` |
| **Templates** | what does it look like? | a control theme, named template parts |
| **Hooks** | where may behaviour change? | a virtual method at the decision point |

The sentence that came out of it: *properties are nouns and adjectives, methods are verbs, events say
what happened, templates say what is rendered, virtual methods define where behaviour may change.*
The longer version is the [API design](/guide/api-design) page.

## Why a method and not a property

The recurring mistake is modelling an action as state. `IsOpen = true` is fine when something *binds*
to it. It is the wrong tool when the caller wants to open the sheet and learn whether it opened,
because a guard vetoed it. A method can return that; a property setter cannot. So `Open` and `Close`
exist, return whether they happened, and the property follows.

The same reasoning put cancellable events in front of the ones that report: a `Closing` that can be
cancelled, then a `Closed` that cannot.

## Why some controls have no methods at all

The easy misreading is "more members is better". It isn't. `Badge`, `Avatar`, `Divider`, `Tooltip` and
`EmptyState` have nothing to *do*; giving them an `Open` or a `Commit` would be invented API with no
meaning. `CheckBox`, `RadioButton` and `Switch` keep Avalonia's own toggle, command and automation
contracts, because wrapping them in a second parallel lifecycle would make them worse to bind to, not
better.

The rule for adding a method is that the control **owns a semantic operation**: a sheet closes, a
picker commits, a list loads more, a range steps. If it doesn't, the property section is the API, and
that is stated on the page rather than apologised for.

## Hooks, sparingly

A virtual method is a promise to keep a signature stable, so each one has to earn it. The ones that
exist sit where an application plausibly wants to change one *rule* without replacing the whole
control: how a value is formatted, how an item is matched, whether a transition is allowed.

Templates handle everything visual. Hooks handle the rest. Neither is a reason to fork.

## What we still say out loud

The API page says plainly that it describes a direction as well as the current state: not every
control exposes every layer yet, and a small value object may only need properties. Writing that down
is the point of the section. A document that claimed completeness would be wrong the first time
someone checked it.

*See [API design](/guide/api-design) and [Extending controls](/guide/extending-controls).*
