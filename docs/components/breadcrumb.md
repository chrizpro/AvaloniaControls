# Breadcrumb

## Presentation and behavior options

Related design reference: [MUI Breadcrumbs API](https://mui.com/material-ui/api/breadcrumbs/). These options use Avalonia properties and templates rather than React slots.

<Example example="breadcrumb-options" poster="/snapshots/fig-breadcrumb-options-light.png" posterDark="/snapshots/fig-breadcrumb-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```xml
<kit:Breadcrumb MaxItems="3" CollapsedLabel="More" Separator="›"
                ItemsSource="{Binding CurrentPath}" />
```

`SeparatorTemplate` renders separator data without changing navigation behavior. `CollapsedLabel` replaces the ellipsis affordance and inherits into breadcrumb items. Clicking it still expands the hidden middle; it is not a navigation command. The current-page crumb remains non-navigating. Use `ItemTemplate` to customize the crumb content.

<Api :rows="[
  { name: 'SeparatorTemplate', type: 'IDataTemplate?', default: 'null', summary: 'Template used to render the separator.' },
  { name: 'CollapsedLabel', type: 'string', default: '…', summary: 'Label of the collapsed-middle expansion affordance.' },
]" />

Shows the path from a root to the current page. Earlier crumbs navigate back; the final crumb names
the current location and is deliberately not interactive.

```xml
<kit:Breadcrumb ItemsSource="{Binding Path}"
                MaxItems="4"
                Command="{Binding NavigateToAncestorCommand}"
                ItemInvoked="OnCrumbInvoked" />
```

<Example example="breadcrumb" poster="/snapshots/fig-breadcrumb-light.png" posterDark="/snapshots/fig-breadcrumb-dark.png" :height="300" caption="Long paths collapse their middle while preserving the root and recent context." />

When the item count exceeds `MaxItems`, an ellipsis replaces the middle. Pressing it expands the
path in place. Bind `IsExpanded` if that disclosure state belongs to your view model. `Command`
receives the item; `ItemInvoked` also provides its original index.

## API

<Api :rows="[
  { name: 'Separator', type: 'object?', default: '/', summary: 'Content drawn between crumbs.' },
  { name: 'MaxItems', type: 'int', default: '0', summary: 'Visible item budget; zero never collapses.' },
  { name: 'IsExpanded', type: 'bool', default: 'false', summary: 'Whether a collapsed path has been disclosed.' },
  { name: 'Command', type: 'ICommand?', default: 'null', summary: 'Runs with the invoked ancestor item.' },
]" />

<Api kind="events" :rows="[
  { name: 'ItemInvoked', type: 'EventHandler<BreadcrumbEventArgs>', summary: 'Reports the ancestor item and its index.' },
]" />
