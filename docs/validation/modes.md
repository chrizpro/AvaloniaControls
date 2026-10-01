# Interaction modes

A rule says whether a value is acceptable. A mode says **when to ask**. Getting it wrong is the
difference between a form that helps and one that nags, so it is its own setting rather than a
side effect of the rules.

`kit:Validation.Mode` is an inherited attached property: set it once on a form and every field
inside it follows, or set it on one field to make an exception.

```xml
<kit:Form kit:Validation.Mode="Lazy">
    <StackPanel>
        <kit:TextField Label="Email" kit:Validation.Rule="required|email" />
        <kit:TextField Label="Postcode" kit:Validation.Rule="pattern:\d{5}" kit:Validation.Mode="Aggressive" />
    </StackPanel>
</kit:Form>
```

## The four modes

| Mode | In one line |
| --- | --- |
| `Eager` | Quiet until the first value is committed; then live until it is valid. **The default.** |
| `Aggressive` | Every change, from the first keystroke. |
| `Lazy` | Only when a value is committed. |
| `Passive` | Only when asked — on submit, or by calling `Validate`. |

The names are the interaction modes from VeeValidate 3, with the same intent; see
[Coming from VeeValidate](/validation/veevalidate).

<Example
  example="validation-modes"
  poster="/snapshots/fig-validation-eager-light.png"
  posterDark="/snapshots/fig-validation-eager-dark.png"
  :height="560"
  caption="The still is one email field through Eager's life. In the live example, switch modes and type." />

## Exactly when each one runs

"Committed" means different things for different controls. For a **text field** it is leaving the
field. For a **choice** — a selection in a dropdown, a ticked box, a slider let go — it is the
moment the choice is made, because there is no later moment at which the person would "leave" it.

| | Typing in a text field | Making a choice | Leaving a field | Changing a field after a failed submit |
| --- | --- | --- | --- | --- |
| `Aggressive` | checks | checks | checks | checks |
| `Eager` | only if it is showing an error | checks | checks | checks |
| `Lazy` | no | checks | checks | only if it is showing an error |
| `Passive` | no | no | no | no |

"Leaving a field" checks it only if its value changed or it is already showing an error — see
[the next section](#tabbing-through-is-not-a-mistake). `Passive` still tracks `IsTouched` and
`IsDirty`; it just never validates on its own.

## Why Eager is the default

Each of the others fails somebody:

- **Aggressive** tells a person their email is wrong while they are still typing it. They see
  "Enter a complete email address" after typing the first letter, which is true and useless.
- **Lazy** leaves an error on screen after it has been fixed, until the field is left again. The
  person has done what was asked and is still being told off.
- **Passive** says nothing until Submit, then says everything at once.

**Eager** takes the good half of each. It stays quiet while the first value is typed, speaks when
the value is committed, and then stops speaking the moment it stops being true. A field that has
never complained never interrupts; a field that has complained tells you as soon as you have fixed it.

## Tabbing through is not a mistake

Two details decide whether a mode feels right, rather than merely correct.

**Tabbing through an empty field is not an error.** A field that was never changed is not checked
when it loses focus; it waits for the submit. Otherwise every field you pass on the way to the one
you meant shouts "required". A field that *was* changed — even if it was emptied again — or that is
already showing an error, is checked when you leave it.

**Focus moving inside one control is not leaving it.** A date field's wheels, a colour picker's
square and its hex box, and a PIN field's boxes all move focus between parts of one control. A field
is left when focus leaves the control as a whole.

## After a submit

Once a form has been submitted, `Form.HasSubmitted` is true, and fields are more eager to correct
themselves: the form has already said what is wrong, and should say when it is fixed.

- `Eager` and `Aggressive` re-check on every change.
- `Lazy` re-checks fields that are showing an error, on every change, until they are valid.
- `Passive` stays passive. It is the mode for "I will call `Validate` when I decide to".

`Form.Reset()` puts all of that back: no messages, nothing touched, nothing submitted.

## Choosing a mode

| If your form… | Use |
| --- | --- |
| Is an ordinary sign-up, settings or checkout form | `Eager` — leave the default |
| Has a field whose rule is a format being typed live, such as a PIN or a postcode | `Aggressive` on that field |
| Is long, and an error appearing under the field you just left is distracting | `Lazy` |
| Has a rule that is expensive, or that you only want to run on request | `Passive`, and call `Validate` |
| Mixes the above | The default on the form, and an exception on the field |

## Reading the state

Three attached properties report what a mode is working from, for styles and bindings of your own:

| Property | True when |
| --- | --- |
| `Validation.IsTouched` | The field has had focus and lost it. |
| `Validation.IsDirty` | The value has changed since it was created or last reset. |
| `Validation.IsValidating` | An [asynchronous rule](/validation/async) is waiting. |

```xml
<!-- A hint that appears only once someone has left the field without a value. -->
<TextBlock Text="We need this to send your receipt."
           IsVisible="{Binding #Email.(kit:Validation.IsTouched)}" />
```
