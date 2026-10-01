# List

## Density and content slots

Inspired by [MUI List](https://mui.com/material-ui/api/list/), row defaults can be configured once on the list.

```xml
<kit:List Header="Recent documents" IsDense="True" DisableGutters="True"
          DividerInset="14,0,0,0">
  <kit:ListRow Content="Release notes" SupportingText="Updated today" />
</kit:List>
```

`Header` and `HeaderTemplate` provide content above the scrolling rows. `IsDense` and `DisableGutters` default to false; `DividerInset` defaults to zero. All three inherit into `ListRow`, while a local row value overrides the group default. Dense rows retain a 44px minimum hit target in touch mode.

`ListRow.LeadingContentTemplate` and `TrailingContentTemplate` customize the existing content slots. Existing item/content templates, selection, supporting text and `ShowDividers` remain available.

A selectable collection of rows. It derives from Avalonia `ListBox`, so selection modes, keyboard
navigation, `ItemsSource`, `ItemTemplate`, and `SelectedItem` use familiar APIs. `ListRow` adds
leading, supporting, and trailing content for static rows; a data template can provide its own row
layout for model collections.

```xml
<kit:List SelectedItem="{Binding SelectedMessage}" SelectionMode="Single">
  <kit:ListRow LeadingContent="◉" SupportingText="Ada Lovelace" TrailingContent="Today">
    Design review
  </kit:ListRow>
  <kit:ListRow LeadingContent="▤" SupportingText="Grace Hopper" TrailingContent="Yesterday">
    Release notes
  </kit:ListRow>
</kit:List>
```

<Example example="list" poster="/snapshots/fig-list-light.png" posterDark="/snapshots/fig-list-dark.png" :height="400" caption="A selected row, supporting text, trailing metadata, and dividers." />

The list uses a virtualizing stack panel, so a long `ItemsSource` does not need every row on
screen. Set `ShowDividers="False"` for a softer grouped list. For a standalone, nonselectable row,
use [List item](/components/list-item).

## API

<Api :rows="[
  { name: 'Items / ItemsSource / ItemTemplate', type: 'collection / IDataTemplate?', summary: 'Inherited collection and row composition.' },
  { name: 'SelectedItem / SelectedIndex / SelectionMode', type: 'inherited', summary: 'ListBox selection state and behavior.' },
  { name: 'ShowDividers', type: 'bool', default: 'true', summary: 'Adds a rule between rows.' },
  { name: 'ListRow.LeadingContent', type: 'object?', default: 'null', summary: 'Content before the main text.' },
  { name: 'ListRow.SupportingText', type: 'string?', default: 'null', summary: 'Secondary line.' },
  { name: 'ListRow.TrailingContent', type: 'object?', default: 'null', summary: 'Content at the end of the row.' },
]" />
