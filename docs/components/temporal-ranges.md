# Date, Time and Timestamp Ranges

## Overview

DateRangeField, TimeRangeField and DateTimeRangeField validate endpoints and duration before changing their atomic Value. Each endpoint of a DateTimeRangeField is a [`DateTimeField`](/components/date-time-field) with `IncludeTime` on.

## Examples

<Example example="range-examples" poster="/images/advanced-examples.svg" :height="760" caption="Run the example to try these features." />

## Usage notes

See the [Advanced controls guide](/guide/advanced-controls) for interaction contracts, application responsibilities and remaining gaps.

## API

### Properties

| Property|Type|Default|Description |
| --- | --- | --- | --- |
| AllowOpenEnded | bool | false | DateRangeField permits a missing endpoint. |
| AllowOvernight | bool | true | TimeRangeField permits midnight crossing. |
| IsReadOnly | bool | false | Prevent endpoint editing and acceptance. |
| MinimumDuration / MaximumDuration | TimeSpan? | null | Limits on accepted duration. |
| Start / End | endpoint field | created | Configure endpoint labels and restrictions. |
| Value | DateRange / TimeRange / DateTimeRange | default | Atomic endpoints; binds two-way. |

### Methods

| Method|Returns|Description |
| --- | --- | --- |
| Accept() | bool | Validate endpoints and interval, then commit. |
| Cancel() | void | Restore both endpoints to the accepted pair. |

### Events

| Event|Arguments|Description |
| --- | --- | --- |
| Accepted | EventArgs | Parent value accepted. |
| Canceled | EventArgs | Parent edit canceled. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|DateTimeandTimestampRanges`. Entries written as `DateTimeandTimestampRanges:state` are selector forms: append the pseudo-class to the type selector, such as `kit|DateTimeandTimestampRanges:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| Kit surface, foreground, primary and outline resources | Shared colors used by the composed/native controls. |
