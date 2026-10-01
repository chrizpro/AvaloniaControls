# Expansion panel

## Layout and transition policies

Like [MUI Accordion](https://mui.com/material-ui/api/accordion/), expansion and appearance can be configured independently.

`HeaderPadding` defaults to `16,12`; `ContentPadding` defaults to `16,4,16,16`. `ShowExpandIcon` and `ShowDivider` default to true. `ExpandIcon` and `CollapseIcon` accept arbitrary content, rendered through optional `IndicatorTemplate`.

```xml
<kit:ExpansionPanel Header="Advanced" HeaderPadding="12,6"
                    ContentPadding="12,4,12,8" ShowDivider="False"
                    ExpandIcon="+" CollapseIcon="−">
  <TextBox Watermark="Optional setting" />
</kit:ExpansionPanel>
```

`IsHeaderEnabled="False"` prevents header activation without disabling body controls or programmatic expansion. `Expanding` and `Collapsing` expose `CancelEventArgs`, including for bound state changes. Compose behavior with event handlers or override `OnExpanding` / `OnCollapsing` in a reusable subclass. `Expanded` and `Collapsed` only observe committed transitions.

One collapsible section with a header and arbitrary content. Use it for a single optional part of
a form or detail view. For coordinated sections, use [Accordion](/components/accordion).

```xml
<kit:ExpansionPanel Header="Advanced settings" Subtitle="Optional controls"
                    IsExpanded="{Binding ShowAdvanced, Mode=TwoWay}">
  <kit:Switch Content="Use compact spacing" />
</kit:ExpansionPanel>
```

<Example example="expansion-panel" poster="/snapshots/fig-expansion-panel-light.png" posterDark="/snapshots/fig-expansion-panel-dark.png" :height="380" caption="An open panel and a closed panel share the same header treatment." />

The header is a button, so pointer and keyboard activation use the same path. `Header` and
`HeaderTemplate` come from Avalonia's `HeaderedContentControl`; `Content` and `ContentTemplate`
allow any body. The default template exposes `PART_HeaderButton`.

## API

<Api :rows="[
  { name: 'Header / HeaderTemplate', type: 'object? / IDataTemplate?', summary: 'Header content and its template.' },
  { name: 'Content / ContentTemplate', type: 'object? / IDataTemplate?', summary: 'Body content and its template.' },
  { name: 'Subtitle', type: 'string?', default: 'null', summary: 'Optional supporting line in the header.' },
  { name: 'IsExpanded', type: 'bool', default: 'false', summary: 'Two-way disclosure state.' },
]" />

<Api kind="methods" :rows="[
  { name: 'Expand() / Collapse() / Toggle()', type: 'void', summary: 'Changes state while preserving its binding.' },
]" />

<Api kind="events" :rows="[
  { name: 'Expanded / Collapsed', type: 'EventHandler', summary: 'Reports a committed state change; subclasses can override OnExpanded or OnCollapsed.' },
]" />
