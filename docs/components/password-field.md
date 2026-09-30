# Password field

A masked text field for credentials and sensitive values.

```xml
<kit:PasswordField Label="Password" Text="{Binding Password}" />
```

<Example example="password-field" poster="/snapshots/password-field-light.png" posterDark="/snapshots/password-field-dark.png" :height="360" caption="PasswordField combines field validation and sizing with password masking and reveal behavior." />

`PasswordField` inherits the standard field properties and adds `IsPasswordRevealed` for an
application-controlled reveal affordance. `Reveal()`, `Conceal()`, and `ToggleReveal()` preserve the
binding and report whether state changed. `RevealChanged` and `OnRevealChanged` support observation
and reusable subclasses.

