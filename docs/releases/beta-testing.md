# Beta manual testing

The latest component depth is ready for hands-on checks. Record the platform, theme, input method,
steps, expected result, and actual result for each problem. This page is a testing guide, not a beta release announcement.

## Charts

Open [Bar Chart](/components/bar-chart), [Line Chart](/components/line-chart), and
[Area Chart](/components/area-chart), then start their live examples.

| Check | Expected behavior |
| --- | --- |
| Enable multiple series and toggle the comparison | Colors remain consistent; the scale follows visible data. |
| Switch bars between grouped and stacked, then horizontal and vertical | Categories line up; positive and negative stacks grow separately from zero. |
| Toggle missing observations and gap spanning on line/area charts | Missing slots retain their positions; connections/fills follow the gap setting. |
| Change interpolation, markers, stroke, and area baseline | Settings combine without losing data or producing stray closing strokes. |
| Change light/dark theme | Grid, series, fills, and controls stay legible. |

For application integration, also try empty collections, one observation, unequal series lengths,
all-hidden series, observable data changes, and fixed bounds. Built-in axes, legends, tooltips,
zoom, and stacked areas remain in the roadmap.

## Data grid

Open [Data Grid](/components/data-grid) and its sorting/search example.

| Check | Expected behavior |
| --- | --- |
| Combine quick search, region filter, minimum total, and paid-only | A row must satisfy every active condition. |
| Sort while filters are active; use Ctrl/Command+header for multiple sorts | Matching rows keep the requested sort order. |
| Filter after advancing a page | Filtering returns to page zero and updates counts. |
| Hide a filtered column in the all-options example | Its filter stays active. |
| Clear filters | All rows return; sorting and selection remain. |
| Filter until no rows match, then clear | Empty state recovers normally. |

The grid now has separate **Pinning and column visibility**, **Column header groups**,
**Expandable row details**, **Cell editing and validation**, and **Checkbox and radio selection**
examples. Open the example matching each check below.

| Check | Expected behavior |
| --- | --- |
| Scroll sideways with both edges frozen | Headers and body cells stay aligned; scrolling content does not overlap pinned cells. |
| Choose any column, pin left/right/unpin, and show/hide it | Body, headers, and summary cells agree; hidden columns keep their configuration and filters. |
| Toggle freezing, resize a leaf column, and toggle grouped headers | Spans follow visible widths; groups split at frozen boundaries. |
| Expand a row and change the sort order in the details example | Expansion follows the same item, with lazy details and correctly measured row height. |
| Use checkbox select-all, partial selection, and radio mode | Checkbox selection affects the current page; radios keep one row selected. |
| Change an Approved checkbox or details switch | The model changes directly, independently of row selection. |
| Edit Customer, Total, or Status, then press Enter or Escape | Enter writes a validated draft; Escape discards it. |
| Clear Customer or type invalid numeric text, then commit | Validation retains the draft and reports an error. |
| Open a status dropdown or use a multiline custom editor | Popup and multiline keys retain their normal behavior. |
| Enable commit-on-blur, or turn editing off mid-edit | Blur commits valid input; disabling editing cancels the draft. |

Open **Row grouping, aggregation, and summary rows** for the grouped version of the playground.

| Check | Expected behavior |
| --- | --- |
| Toggle status grouping, sort Total, and search | Groups contain only matching data; sorting orders rows within groups. |
| Enable subtotals and table summaries | Group subtotals cover the complete matching group; fixed summaries cover all matches and selected rows respectively. |
| Set page size to 3, advance pages, and compare totals | Match totals stay the same; groups repeat their header and full-group subtotal on each page segment. |
| Select/deselect rows or use select-all | The selected summary follows current-page selection; headers and subtotals cannot be selected. |
| Sort Total while groups and summaries are visible | Rows sort inside groups; group subtotals and matching-data totals retain their values. |
| Scroll vertically with grouped column headers and summaries visible | Every column-header level and table summary stays fixed; group subheaders/subtotals scroll with data. |
| Toggle subtotals and table summary rows independently | Only the corresponding summary area changes. |

For application integration, also combine edits, pinned/hidden columns, and grouped totals. Check
that edits recalculate totals and move rows between groups, hidden aggregates remain available, and
summary cells follow column widths and pinning. Expansion should survive filtering and paging.

Also check keyboard selection, resize handles, loading state, and narrow layouts. Remote paging,
collapsible row groups, column reordering, and whole-row edit transactions remain follow-on work.

## Numeric field

Open [Numeric Field](/components/numeric-field). Its live example exposes commit timing, culture,
precision, keyboard stepping, and read-only mode.

| Check | Expected behavior |
| --- | --- |
| Type with PropertyChanged, LostFocus, and Explicit policies | The committed-value label follows the selected policy. |
| Press Enter, or leave the field in LostFocus mode | Valid text commits and formats. |
| Edit in Explicit mode, then press Escape | Text returns to the last committed value. |
| Choose en-US, de-DE, or fr-FR | Decimal and grouping separators follow that culture. |
| Change precision and test values near the bounds | Values round, then clamp; display formatting is independent. |
| Press Up/Down and Shift+Up/Down | Values step by 0.25 or 10 within the demo bounds. |
| Disable spinning or enable read-only mode | Keyboard stepping follows the option; read-only blocks commits. |
| Type invalid text, NaN, or infinity, then commit | The prior value survives and text remains editable. |

## Radar chart and Sparkline

Open [Radar Chart](/components/radar-chart) and [Sparkline](/components/sparkline) under Graphs.

| Check | Expected behavior |
| --- | --- |
| Toggle multiple series and the comparison profile | Profiles use the same scale and retain their own colors. |
| Change radar grid shape, labels, fills, and markers | Each option updates independently in both themes. |
| Use unequal profile lengths or non-finite observations in an application | Missing observations leave gaps and suppress polygon fill. |
| Change observable labels and values, then detach and reattach the chart | Attached charts redraw; detached charts release subscriptions. |
| Change Sparkline between Line, Area, and Bar | The compact metric example updates alongside its value. |

## Before selecting a beta

Run these checks on the desktop app and browser playground, with keyboard and pointer input,
in both themes and at a narrow viewport. Test consuming the library from a separate application,
including bindings and token overrides. Track failures and platform limitations before assigning
a beta version or publishing packages.

