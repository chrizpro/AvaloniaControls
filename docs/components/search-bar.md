# Search bar

A clearable search-entry surface for filtering collections and finding content.

```xml
<kit:SearchBar Watermark="Search projects" Text="{Binding Query}" />
```

<Example example="search-bar" poster="/snapshots/search-bar-light.png" posterDark="/snapshots/search-bar-dark.png" :height="360" caption="SearchBar is independently demoable and retains native text editing behavior." />

Use `Text` for the query and inherited field settings for labels, supporting text, sizing, disabled state, and visual treatment.

