# Text field

A single-line field with label, helper/error text, filled and outlined treatments, and the `ControlSize` ramp.

```xml
<kit:TextField Label="Name" Text="{Binding Name}" HelperText="Shown to your team" IsClearable="True" />
```

<Example example="text-field" poster="/snapshots/fig-text-field-variants-light.png" posterDark="/snapshots/fig-text-field-variants-dark.png" :height="360" caption="The same native editing, selection, IME and keyboard behavior is retained from Avalonia TextBox." />

## Validation and disabled

`ErrorText` is the switch: a non-empty value turns the outline to the danger colour and takes the
place of `HelperText`, so there is nothing to clear to show one or the other.

<Figure src="/snapshots/fig-text-field-validation-light.png" dark="/snapshots/fig-text-field-validation-dark.png" alt="A field in its error state beside a disabled field" />

```xml
<kit:TextField Label="Email"
               Text="{Binding Email}"
               HelperText="We never share it"
               ErrorText="{Binding EmailError}" />
```

To have rules fill `ErrorText` for you — required, email, a minimum length, a match with another
field — see [Validation](/guide/validation):

```xml
<kit:TextField Label="Email" kit:Validation.Rule="required|email" />
```

## Sizes

<Figure src="/snapshots/fig-text-field-sizes-light.png" dark="/snapshots/fig-text-field-sizes-dark.png" alt="Small, medium and large text fields" />

`Size` sets the height and type together. On touch, every size is raised to the 44px target floor.

## API

`TextField` exposes `Label`, `HelperText`, `ErrorText`, `Variant`, `Size`, and inherited `Text`, `Watermark`, `IsReadOnly`, and `IsEnabled` properties. Use `IsClearable` when clearing is a useful recovery action.

## Intent API

`SetText()` and `ClearText()` preserve a two-way `Text` binding. `Submit()` raises `Submitted`; set
`SubmitOnEnter` when Enter should use that path. `TextCleared`, `Submitted`, `OnTextCleared`, and
`OnSubmitted` provide event and inheritance routes for specialized fields. Multiline `TextArea`
leaves `SubmitOnEnter` off so Enter remains a newline.

