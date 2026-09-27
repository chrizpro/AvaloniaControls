# Text area

A multiline field for notes, descriptions, and longer-form input.

```xml
<kit:TextArea Label="Release notes" Text="{Binding Notes}" HelperText="Visible to your team" />
```

<Example example="text-area" poster="/snapshots/text-area-light.png" posterDark="/snapshots/text-area-dark.png" :height="360" caption="TextArea keeps Avalonia's native multiline editing, selection, and input-method behavior." />

`TextArea` inherits field labels, supporting/error text, filled/outlined variants, and sizing from `TextField`, while enabling multiline input.

