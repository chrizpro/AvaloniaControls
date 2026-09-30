# Date and time fields

`DateField` and `TimeField` put a label, helper text and an error message around a date or time
picker, so they sit in a form like every other field in the library.

<Example
  example="date-field"
  poster="/snapshots/fig-date-field-light.png"
  posterDark="/snapshots/fig-date-field-dark.png"
  :height="600"
  caption="Press a field to open its wheels." />

```xml
<kit:DateField Label="Due date" SelectedDate="{Binding Due}" ErrorText="{Binding DueError}" />
<kit:TimeField Label="Reminder" SelectedTime="{Binding Reminder}" MinuteIncrement="5" />
```

The picker inside each is the framework's `DatePicker` or `TimePicker`. Their wheels are already sized
for a finger and already handle calendars, month lengths and clock formats, which is a great deal not
to reimplement. `SelectedDate` and `SelectedTime` bind two-way and may be null.

`ErrorText` works as it does on [`TextField`](/components/text-field): a non-empty value switches the
field to its error appearance and takes the place of `HelperText`.

## Not in this version

The wheels are drawn by the application theme — `FluentTheme` in the usual setup — rather than by this
library's tokens, and they open in a popup rather than a sheet on a phone. Both are the next step for
these two; the API above will not change when they are done.

## API

<Api :rows="[
  { name: 'Label', type: 'string?', default: 'null', summary: 'Caption above the picker.' },
  { name: 'HelperText', type: 'string?', default: 'null', summary: 'Guidance below the picker.' },
  { name: 'ErrorText', type: 'string?', default: 'null', summary: 'Validation message. Non-empty switches to the error appearance and replaces HelperText.' },
  { name: 'DateField.SelectedDate', type: 'DateTimeOffset?', default: 'null', summary: 'The chosen date. Binds two-way.' },
  { name: 'DateField.MinYear / MaxYear', type: 'DateTimeOffset', default: '1900 / 2100', summary: 'The range of years offered.' },
  { name: 'TimeField.SelectedTime', type: 'TimeSpan?', default: 'null', summary: 'The chosen time of day. Binds two-way.' },
  { name: 'TimeField.MinuteIncrement', type: 'int', default: '1', summary: 'Step between the minutes offered.' },
  { name: 'TimeField.Is24Hour', type: 'bool', default: 'false', summary: 'Uses a 24-hour clock instead of AM and PM.' },
]" />

### Methods and events

`DateField.SetDate()` / `ClearDate()` enforce the year range and raise `DateCommitted`.
`TimeField.SetTime()` / `ClearTime()` reject values outside one day and raise `TimeCommitted`.
Both preserve their two-way bindings and expose protected `On…Committed` hooks.
