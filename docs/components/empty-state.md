# Empty State

## Overview

What a screen shows in place of content it does not have: an icon, a title, a line of explanation and a way forward.

## Examples

### Presentation and behavior options

<Example example="empty-state-options" poster="/snapshots/fig-empty-state-options-light.png" posterDark="/snapshots/fig-empty-state-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```xml
<kit:EmptyState Title="No documents" Description="Create your first document."
                Icon="▤" IconSize="80" ContentSpacing="16">
  <kit:Button Content="Create document" Command="{Binding CreateCommand}" />
</kit:EmptyState>
```

`IconTemplate` can render illustrations or view-model data instead of a glyph. `IconSize` sizes its surrounding surface; `ContentSpacing` controls the gap between sections. Both reject negative/non-finite values. Keep recovery actions in the inherited content slot, using `ContentTemplate` when they are data-driven.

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

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Content` | `object?` | `null` | Optional action region. |
| `ContentSpacing` | `double` | `8d` | Gap between the empty-state content sections. |
| `Description` | `string?` | `null` | Explanation and direction. |
| `Icon` | `object?` | `null` | Optional glyph or image above the title. |
| `IconSize` | `double` | `64d` | Size of the illustration surface. |
| `IconTemplate` | `IDataTemplate?` | `null` | Template for the illustration or icon. |
| `Title` | `string?` | `null` | Short statement of what is missing. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| — | — | No component-specific public methods. Standard Avalonia methods remain available. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| — | — | No component-specific public events. Standard Avalonia input and lifecycle events remain available. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|EmptyState`. Entries written as `EmptyState:state` are selector forms: append the pseudo-class to the type selector, such as `kit|EmptyState:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `EmptyState` | Apply styles to this control type. Replace its ControlTheme when the visual structure needs to change. |
| `KitBrushForeground` | Foreground brush from the active theme. |
| `KitBrushForegroundMuted` | Foreground Muted brush from the active theme. |
| `KitBrushPrimarySubtle` | Primary Subtle brush from the active theme. |
| `KitBrushPrimaryText` | Primary Text brush from the active theme. |
| `KitFontSizeLg` | Font Size Lg theme metric. |
| `EmptyState:has-action` | State selector maintained by the control; use it in styles to customize that state. |
| `EmptyState:has-description` | State selector maintained by the control; use it in styles to customize that state. |
| `EmptyState:has-icon` | State selector maintained by the control; use it in styles to customize that state. |
