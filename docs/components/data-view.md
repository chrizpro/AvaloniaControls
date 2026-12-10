# Data View

## Overview

`DataView` shows a collection as a list or as wrapping cards, with search, selection and paging built in. It is for data you want to lay out in your own way, where a [Data Grid](/components/data-grid)'s rows and columns are the wrong shape: a gallery, a set of project cards, a feed. Its strength is loading from a server a page at a time, when the total is not known in advance.

## Examples

<Example example="data-view-examples" poster="/snapshots/fig-data-view-light.png" posterDark="/snapshots/fig-data-view-dark.png" :height="800" caption="Search, load more, switch to cards, or tick the failing request to see Retry. Cancel stops a load in progress." />

```csharp
var model = new DataCollectionModel
{
    PageSize = 8,
    ItemKeySelector = item => ((Project)item).Name,
    SearchTextSelector = item => ((Project)item).Name,
};
model.DataSource = async (query, token) =>
{
    var page = await api.GetProjectsAsync(query.Search, query.PageIndex, query.PageSize, token);
    return new(page.Items, null, page.HasMore);   // total unknown, more pages available
};

var view = new DataView
{
    Model = model,
    IncrementalLoading = true,
    IsMultiple = true,
    ItemTemplate = new FuncDataTemplate<Project>((project, _) => new TextBlock { Text = project?.Name }),
};
await model.ReloadAsync();
```

The control and its data are separate. A `DataCollectionModel` holds the query, the loaded items, the selection and the loading state, and `DataView` draws it. That keeps paging and loading logic out of your view, and the same model contract is used by [Data Grid](/components/data-grid), so a remote loader written for one works for the other.

### Local data

For a list already in memory, set `ItemsSource` on the model. Search, paging and selection work over it with no loader.

```csharp
var model = new DataCollectionModel { ItemsSource = projects, PageSize = 20 };
```

### Remote data

Set `DataSource` to an async callback that receives a query, with the search text and page, and a cancellation token, and returns a page of items. Return the total count when you know it, or `null` when you do not and a flag saying whether another page exists. Only one request is in flight: a new search or page cancels the one before it.

The model reports what is happening in `IsLoading`, `LoadError` and `IsExhausted`. When a page fails, the view shows the message and a **Retry** button. `RetryAsync()` loads the page that failed, and `CancelLoad()` stops a request in progress.

### Layout

`Layout` is `List`, the default, or `Tiles`. A list is virtualized, so thousands of rows cost no more than a screenful. Tiles wrap across the width and are not virtualized, which suits a page or two of cards but not an endless feed.

### Paging or "load more"

By default the view shows a page footer with page size and first, previous, next and last. Set `IncrementalLoading` for a feed: the footer becomes **Load previous** and **Load more** buttons, and items append to the list. Loading previous items keeps your place in the list. Set `AutoLoadThreshold` to a distance in pixels and the next page loads on its own as people scroll near the end.

### Selection

Selection follows each item's key, from `ItemKeySelector`, and not its position, so a selected item stays selected when it moves to a new page or the list reloads. `IsMultiple` allows several. `IsReadOnly` shows the selection without letting people change it. The selected keys are in `Model.SelectedKeys`.

## Usage notes

Use a Data View when each record is a card, a tile or a custom row, and especially when the total is unknown. Use a [Data Grid](/components/data-grid) when records are rows of comparable columns, and a plain [List](/components/list) for a short, local list with no paging. See the [Data workflows guide](/guide/data-workflows) for the query and selection contracts and what your application is responsible for.

## API

Component members and the commonly used inherited members are listed below. Standard Avalonia layout, focus, and input members remain available. A default of `—` indicates a computed or runtime value.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `AutoLoadThreshold` | `double?` | `null` | Distance from the end, in pixels, at which the next page loads. Null loads only on request. |
| `IncrementalLoading` | `bool` | `false` | Load more and load previous buttons in place of the page footer. |
| `IsMultiple` | `bool` | `false` | Allows several items to be selected. |
| `IsReadOnly` | `bool` | `false` | Shows the selection without letting people change it. |
| `ItemTemplate` | `IDataTemplate?` | `null` | How each item is drawn. |
| `Layout` | [`DataViewLayout`](/csharp/data-view-layout) | `List` | A virtualized `List`, or wrapping `Tiles`. |
| `Model` | `DataCollectionModel` | a private model | The query, the loaded items, the selection and the loading state. |
| `Model.DataSource` | `Func<DataGridQuery, CancellationToken, Task<DataGridPage>>?` | `null` | Loads a page from a server. |
| `Model.IsExhausted` | `bool` | `—` | The last page loaded and there is no more. |
| `Model.IsLoading` | `bool` | `false` | A request is pending. |
| `Model.ItemKeySelector` | `Func<object, object>` | the item | A stable key for selection and for removing duplicates. |
| `Model.ItemsSource` | `IEnumerable?` | `null` | A local source, used when there is no `DataSource`. |
| `Model.LoadError` | `string?` | `null` | The message from a failed or canceled load. |
| `Model.PageSize` | `int` | `10` | Items per page. |
| `Model.SearchText` | `string?` | `null` | The current search. Changing it returns to the first page. |
| `Model.SearchTextSelector` | `Func<object, string>` | `ToString()` | The text a search looks in. |
| `Model.SelectedKeys` | `ObservableCollection<object>` | empty | The keys of the selected items. |
| `Model.TotalCount` | `int?` | `null` | The total when known, otherwise null. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `LoadPreviousAsync()` | `Task` | Adds the previous page above the list and keeps your place in it. |
| `Model.CancelLoad()` | `void` | Cancels the pending request. |
| `Model.Dispose()` | `void` | Cancels loading and stops watching the source. |
| `Model.LoadNextAsync()` | `Task` | Adds the next page when there is one. |
| `Model.ReloadAsync()` | `Task` | Replaces the loaded items for the current query and page. |
| `Model.RetryAsync()` | `Task` | Loads again the page that failed or was canceled. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `Model.Changed` | `EventArgs` | The results, the loading state or the selection changed. |

### Styling

<!-- styling-reference-note -->

This table is a styling reference, not a list of properties to set on the control. Use the component type in an Avalonia selector—for example, `kit|DataView`. Entries written as `DataView:state` are selector forms: append the pseudo-class to the type selector, such as `kit|DataView:state`. Entries beginning with `Kit` are theme resources; reference them with `{DynamicResource …}` in a setter. See the [Styling guide](/guide/styling) for complete examples.


| Token or style target | Purpose |
| --- | --- |
| `DataView` | Apply styles to this control type. The list, search field, page footer and buttons use their own themes. |
| `KitBrushOutline` | The border around the list. |
| `KitBrushPrimarySubtle` | A selected item. |
| `KitBrushSurfaceVariant` | An item under the pointer. |
