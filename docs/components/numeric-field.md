# Numeric field

A field for a bounded editable number.

```xml
<kit:NumericField Label="Quantity" Value="{Binding Quantity}" Minimum="1" Maximum="10" />
```

<Example example="numeric-field" poster="/snapshots/fig-numeric-field-light.png" posterDark="/snapshots/fig-numeric-field-dark.png" :height="360" />

`Value` is two-way and constrained to `Minimum` through `Maximum`; `FormatString` controls how a committed value is rendered. It inherits the field family’s labels, support/error text, variants, and sizes.

`Step` drives `Increase()` and `Decrease()`. `SetNumericValue()` clamps and commits from code, while
`CommitText()` parses the current text using the current culture. `ValueCommitted` observes a
successful intent and `ParseFailed` separates invalid input from an unchanged value; derived fields
can override the corresponding protected hooks.

```xml
<kit:NumericField Label="Budget" Maximum="100000" FormatString="N0" Value="{Binding Budget}" />
<kit:NumericField Label="Tax rate" FormatString="0.0" Variant="Filled" Value="{Binding TaxRate}" />
```

Set `Maximum` before `Value` in XAML when the value is above the default maximum of 100: the value
is clamped as it is set.

For a small count moved one step at a time, a [stepper](/components/stepper) is quicker with a
thumb than a keyboard.
