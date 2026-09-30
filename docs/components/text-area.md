# Text area

A multiline field for notes, descriptions, and longer-form input.

```xml
<kit:TextArea Label="Release notes" Text="{Binding Notes}" HelperText="Visible to your team" />
```

<Example example="text-area" poster="/snapshots/fig-text-area-light.png" posterDark="/snapshots/fig-text-area-dark.png" :height="360" caption="TextArea keeps Avalonia's native multiline editing, selection, and input-method behavior." />

`TextArea` inherits field labels, supporting/error text, filled/outlined variants, and sizing from `TextField`, while enabling multiline input.

```xml
<!-- Filled, with a watermark and no label text above it. -->
<kit:TextArea Variant="Filled" Watermark="What could be better?" Text="{Binding Feedback}" />

<!-- Validation works exactly as it does on TextField. -->
<kit:TextArea Label="Description" Text="{Binding Description}" ErrorText="{Binding DescriptionError}" />
```

Enter inserts a newline. Unlike `TextField`, a text area never submits on Enter.
