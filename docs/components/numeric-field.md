# Numeric field

A field for a bounded editable number.

```xml
<kit:NumericField Label="Quantity" Value="{Binding Quantity}" Minimum="1" Maximum="10" />
```

<Example example="forms" poster="/snapshots/form-controls-light.png" posterDark="/snapshots/form-controls-dark.png" :height="720" />

`Value` is two-way and constrained to `Minimum` through `Maximum`; `FormatString` controls how a committed value is rendered. It inherits the field family’s labels, support/error text, variants, and sizes.


