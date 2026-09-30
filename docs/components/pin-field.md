# PIN field

`PinField` takes a one-time code or a PIN into a row of single-character boxes.

<Example
  example="pin-field"
  poster="/snapshots/fig-pin-field-light.png"
  posterDark="/snapshots/fig-pin-field-dark.png"
  :height="600"
  caption="Type, paste a code with spaces in it, or turn masking on." />

```xml
<kit:PinField Length="6" Text="{Binding Code}" Completed="OnCodeCompleted" />
```

The boxes are a drawing of `Text`, not six separate fields with focus hopping between them.
`PinField` derives from `TextBox` and keeps a real, invisible text presenter, which is what makes the
things that matter on a phone work: the field asks for the numeric soft keyboard, and a pasted code
lands in every box at once.

What is typed or pasted is cleaned before it is kept. With `DigitsOnly`, anything that is not a digit
is dropped, so `123 456` and `123-456` both fill six boxes; whatever is left is cut to `Length`.
`Completed` is raised when the last box fills — the moment to verify, without a submit button.

Set `HasError` when a code is rejected. Clearing `Text` and leaving focus in the field lets the user
try again straight away.

For intent-driven flows, `SetCode()` routes restored or pasted input through the same sanitizer,
`ClearCode()` optionally clears the error state, and `TrySubmit()` succeeds only for a complete
code. Override `OnCompleted` or `OnSubmitted` for reusable verification behavior.

## API

<Api :rows="[
  { name: 'Text', type: 'string?', default: 'null', summary: 'The code. Inherited from TextBox; binds two-way.' },
  { name: 'Length', type: 'int', default: '6', summary: 'How many boxes, from 1 to 12.' },
  { name: 'IsMasked', type: 'bool', default: 'false', summary: 'Shows a dot in place of each character.' },
  { name: 'DigitsOnly', type: 'bool', default: 'true', summary: 'Accepts digits alone, and asks for the numeric keyboard.' },
  { name: 'HasError', type: 'bool', default: 'false', summary: 'Switches the boxes to their error appearance.' },
  { name: 'IsComplete', type: 'bool', summary: 'Whether every box is filled.' },
  { name: 'Cells', type: 'IReadOnlyList<PinCell>', summary: 'The boxes as the template draws them.' },
]" />

### Methods

<Api kind="methods" :rows="[
  { name: 'SetCode(code)', type: 'void', summary: 'Sets a code through normal sanitization.' },
  { name: 'ClearCode(clearError)', type: 'void', summary: 'Clears the code and optionally HasError without replacing bindings.' },
  { name: 'TrySubmit()', type: 'bool', summary: 'Raises Submitted only when every box is filled.' },
]" />

### Events

<Api kind="events" :rows="[
  { name: 'Completed', type: 'EventArgs', summary: 'The last box was filled.' },
  { name: 'Submitted', type: 'EventArgs', summary: 'TrySubmit accepted a complete code.' },
]" />
