# Coming from VeeValidate

If you have built forms with VeeValidate, most of this will be familiar — the interaction modes are
named for its. This page maps the ideas across so you can find the equivalent without reading the
whole section.

It is a comparison of ideas, not a claim of compatibility. VeeValidate validates against a schema or
per-field functions and works through composables; Kit attaches rules to controls and works through
attached properties. The two are shaped by the platforms they run on.

## The names

The left column is the usual names from `@vee-validate/rules`.

| In VeeValidate | Here | Notes |
| --- | --- | --- |
| `required` | `required` / `RequiredRule` | Also covers an unchecked box, an empty selection and an empty list. |
| `email` | `email` / `EmailRule` | Deliberately loose: something, `@`, a domain with a dot. |
| `min`, `max` (length) | `min:8`, `max:40` | Characters for text, items for a list. |
| `min_value`, `max_value`, `between` | `range:1,10` | Either end can be left out: `range:1,`. |
| `regex` | `pattern:\d{5}` | Anchored: it must match the whole value. |
| `confirmed` | `matches:Password` | By the other control's `Name`. |
| (a `regex`, or your own rule) | `url` / `UrlRule` | Absolute `http` or `https` only. |
| A custom rule function | `CustomRule` / a `ValidationRule` subclass | [Writing your own rules](/validation/custom-rules). |
| An async rule | `CustomAsyncRule` | Debounced and cancellable. [Asynchronous rules](/validation/async). |
| A custom or translated message | `Message="…"` on the rule | `{0}` is the field's name. Bindable, so it can come from your localisation. |

## Interaction modes

The modes are the same four, with the same intent.

| Mode | When it validates |
| --- | --- |
| `Aggressive` | On every change. |
| `Lazy` | When a value is committed — on leaving the field, or when a choice is made. |
| `Passive` | Only when asked: on submit, or by calling `Validate`. |
| `Eager` | Quietly until the value is committed once; then on every change until it is valid. **The default here.** |

See [Interaction modes](/validation/modes) for the exact behaviour, including the two details that
decide whether it feels right: a tabbed-through empty field is not an error, and a *choice* is
committed as it is made.

## Field state

| In VeeValidate | Here |
| --- | --- |
| `meta.touched` | `Validation.IsTouched` |
| `meta.dirty` | `Validation.IsDirty` (and `Form.IsDirty` for the whole form) |
| `meta.pending` | `Validation.IsValidating` |
| `errorMessage` | `Validation.Error` |
| `<ErrorMessage name="…">` | `ValidationMessage` with `For="{Binding #Field}"` |
| `errors` on a form | `Form.Errors`, `HasErrors`, `ErrorCount` |
| `handleSubmit` | `Form.SubmitCommand` / `SubmitAsync()` |
| `resetForm` | `Form.ResetCommand` / `Reset()` |
| `validate()` | `Validation.Validate(control)` / `Form.Validate()` |
| `meta.valid` for the form | `!Form.HasErrors`, after a validate |

`IsTouched` and `IsDirty` are attached properties, so they bind and style like any other:

```xml
<TextBlock Text="Checking…" IsVisible="{Binding #Username.(kit:Validation.IsValidating)}" />
```

## What is different

- **Rules live on controls, not in a schema.** There is no `useForm({ validationSchema })`. If your
  rules belong to a model, put them there and use `INotifyDataErrorInfo`; Kit shows what Avalonia's
  binding validation gives it, and does not duplicate it.
- **A message goes where the control already shows errors.** Where VeeValidate leaves rendering
  wholly to you, the text field family, `Dropdown`, `Slider` and the date, time and colour fields
  already have an `ErrorText` slot, and the message is written there.
- **A message you set yourself wins.** An `ErrorText` you assign — from a server, say — sits above
  the rules' messages until you clear it.
- **No plugin or configuration layer.** Rules are `AvaloniaObject`s: derive from `ValidationRule`
  and bind your properties in XAML, rather than registering by name.
- **Focus is part of submit.** A failed submit moves focus to the first field with a problem
  (`FocusFirstInvalid`, on by default).

## A translation, side by side

The same email field in a Vue component:

```vue
<Field name="email" rules="required|email" v-slot="{ field, errorMessage }">
  <input v-bind="field" />
  <span>{{ errorMessage }}</span>
</Field>
```

and here:

```xml
<kit:TextField Label="Email" kit:Validation.Rule="required|email" />
```

The control draws its own message, so there is no slot to write. If you want the message elsewhere,
use `kit:Validation.Error` or a `ValidationMessage`.
