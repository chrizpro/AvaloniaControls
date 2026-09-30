# Search bar

A clearable search-entry surface for filtering collections and finding content.

```xml
<kit:SearchBar Watermark="Search projects" Text="{Binding Query}" />
```

<Example example="search-bar" poster="/snapshots/fig-search-bar-light.png" posterDark="/snapshots/fig-search-bar-dark.png" :height="360" caption="SearchBar is independently demoable and retains native text editing behavior." />

Use `Text` for the query and inherited field settings for labels, supporting text, sizing, disabled state, and visual treatment.

`SearchBar` enables `SubmitOnEnter` by default. Observe the inherited `Submitted` event for an
explicit search while continuing to use `Text` for live filtering. `ClearText()` and `TextCleared`
handle query reset without replacing bindings.

```xml
<!-- Live filtering: the query is the text. -->
<kit:SearchBar Watermark="Filter" Size="Small" Text="{Binding Filter}" />

<!-- An explicit search on Enter. -->
<kit:SearchBar Watermark="Search messages" Size="Large" Submitted="OnSearchSubmitted" />
```

Use `Small` in a desktop toolbar and `Large` at the top of a phone screen, where it is the first
thing a thumb reaches for.
