---
title: Eager is the default
date: 2026-09-30
description: A form should stay quiet while you type and speak up the moment it can help. How the four validation modes decide, and the bugs that building them turned up.
tags: [Validation, Design]
---

# Eager is the default

The question that matters most in a validation system is rarely *what is valid*. It is **when to say
so**. A form that tells you your email is wrong after you have typed one letter is correct, and
infuriating. A form that waits until Submit and then lists everything is correct, and exhausting.

The validation in this library separates the two questions on purpose. A **rule** says whether a value
is acceptable. A **mode** says when to ask. The control says where to put the answer. None of the three
knows about the others, which is what lets you change one without touching the rest.

## Four answers to "when"

The modes are the interaction modes from VeeValidate 3, because they are the best-known names for a
real set of choices:

- **Aggressive** — on every change.
- **Lazy** — when a value is committed.
- **Passive** — only when asked.
- **Eager** — quiet at first, then live.

Each of the first three fails somebody.

*Aggressive* is truthful and useless in the first second: "Enter a complete email address" after you
type `a`. The form is not wrong; it is early. *Lazy* leaves the error on screen after you have fixed
it, until you leave the field again, so a person who has done exactly what was asked is still being
told off. *Passive* defers everything to a Submit that then has to say everything at once.

**Eager** takes the good half of each. It is silent while the first value is typed. It speaks when the
value is committed. And once it has spoken, it re-checks on every change, so the message goes the
instant it stops being true. A field that has never complained never interrupts; a field that has
complained tells you as soon as you fix it. That is why it is the default.

## Two details that decide whether it feels right

A mode that is correct on paper can still feel wrong. Two small decisions did most of the work.

**Tabbing through an empty field is not an error.** The obvious implementation checks a field when it
loses focus. Then every field you pass on the way to the one you meant shouts "required". So a field
that was never changed is not checked on leaving; it waits for the submit. A field that *was* changed —
even if it was emptied again — or that is already showing an error, is checked.

**A choice is committed as it is made.** "Committed" means something different for different controls.
For a text field it is leaving the field. For a dropdown, a check box or a slider there is no later
moment at which the person "leaves" the value, so the choice is the commit. Picking from a dropdown or
ticking a box is checked straight away.

There is one more: focus moving *inside* a control is not leaving it. A date field's wheels and a PIN
field's boxes pass focus between parts of one control, and a field is only left when focus leaves all of
it.

## After the first submit

Once a form has been submitted, the usual contract changes. The form has already said what is wrong; it
should say when it is fixed. So after a submit, Eager and Aggressive fields re-check on every change,
and Lazy fields re-check while they are showing an error. Passive stays passive — it is the mode for
"I will call `Validate` when I decide to".

## Messages go where errors already go

The other half of the design is the answer. Instead of inventing a place to show messages, a failed
rule writes into the control's own `ErrorText`, so a validated text field looks like every other
text field with an error. Controls with no such slot — a check box, a switch — get an `invalid` class
and a `ValidationMessage` to put the words under them.

The message is written *beneath* anything the application sets. A server's "that address is already
registered" assigned to `ErrorText` wins over the rules' message for as long as it holds text.

## What building it found

Two bugs came out of writing the documentation for this, which is the best argument for writing it.

**The empty binding.** The rule's message was written at a lower priority than a value you set, which
is what makes the server's message win. But a binding to a view-model property that is `null` is also a
value you set. An `ErrorText` bound to `EmailError` — usually null — silently hid every rule message on
the field. The fix is to notice when the application's value is *empty* and write the rule's message as
a current value, which the binding replaces the next time it has something to say, and to release it
only if it is still ours.

**The double ask.** `ValidateAsync` ran the synchronous rules, which started the asynchronous ones and
did not wait, and then ran the asynchronous ones again to wait for them. Every explicit validation of a
field with a server check sent the request twice. Now the first pass is told not to start them.

Both are pinned by tests, and the first is exactly the kind that is invisible until the day a server
error is cleared.

## What it is not

It is not a schema. There is no `validationSchema` you write once and apply to a form; rules live on
controls. When the rules belong to the model, implement `INotifyDataErrorInfo` and let Avalonia carry
them. Keeping that boundary is what keeps the library small enough to hold in your head.

*Read the [Validation section](/validation/), starting with [Interaction modes](/validation/modes).*
