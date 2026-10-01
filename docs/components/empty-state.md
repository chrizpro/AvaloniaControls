# Empty state

## Presentation and behavior options

<Example example="empty-state-options" poster="/snapshots/fig-empty-state-options-light.png" posterDark="/snapshots/fig-empty-state-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```xml
<kit:EmptyState Title="No documents" Description="Create your first document."
                Icon="▤" IconSize="80" ContentSpacing="16">
  <kit:Button Content="Create document" Command="{Binding CreateCommand}" />
</kit:EmptyState>
```

`IconTemplate` can render illustrations or view-model data instead of a glyph. `IconSize` sizes its surrounding surface; `ContentSpacing` controls the gap between sections. Both reject negative/non-finite values. Keep recovery actions in the inherited content slot, using `ContentTemplate` when they are data-driven.

<Api :rows="[
  { name: 'IconTemplate', type: 'IDataTemplate?', default: 'null', summary: 'Template for the illustration or icon.' },
  { name: 'IconSize', type: 'double', default: '64d', summary: 'Size of the illustration surface.' },
  { name: 'ContentSpacing', type: 'double', default: '8d', summary: 'Gap between the empty-state content sections.' },
]" />

Explains why a view has no content and gives the user a useful next step. It works well inside an
empty [List](/components/list), grid, or search result view.

```xml
<kit:EmptyState Icon="▤" Title="No projects yet"
                Description="Create a project to organize your work.">
  <kit:Button Content="Create project" Command="{Binding CreateProjectCommand}" />
</kit:EmptyState>
```

<Example example="empty-state" poster="/snapshots/fig-empty-state-light.png" posterDark="/snapshots/fig-empty-state-dark.png" :height="400" caption="A specific explanation and a direct next action." />

The inherited `Content` is the action region, so it can hold a button, link, or custom content.
Each region is optional; the layout closes up when an icon, description, or action is absent.

## API

<Api :rows="[
  { name: 'Icon', type: 'object?', default: 'null', summary: 'Optional glyph or image above the title.' },
  { name: 'Title', type: 'string?', default: 'null', summary: 'Short statement of what is missing.' },
  { name: 'Description', type: 'string?', default: 'null', summary: 'Explanation and direction.' },
  { name: 'Content / ContentTemplate', type: 'object? / IDataTemplate?', default: 'null', summary: 'Optional action region.' },
]" />
