using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AvaloniaControls.Inspector;

internal sealed record InspectorActivity(DateTimeOffset Time, string Category, string Source, string Operation,
    string Outcome, string? Detail = null, double? DurationMs = null, long? RequestId = null, int? StatusCode = null, string? CorrelationId = null)
{
    public string Summary => Outcome + (Detail == null ? "" : $" | {Detail}")
        + (DurationMs is { } ms ? $" | {ms:0.0} ms" : "");
}

internal sealed class InspectorActivityJournal : IDisposable
{
    private readonly Control _window;
    private readonly InspectorHttpMocks? _mocks;
    private readonly IDisposable _listener;
    private IDisposable? _navigation;
    private readonly Queue<InspectorActivity> _entries = new();
    private bool _disposed;

    public InspectorActivityJournal(Control window, InspectorHttpMocks? mocks)
    {
        _window = window;
        _mocks = mocks;
        _listener = DiagnosticListener.AllListeners.Subscribe(new Observer<DiagnosticListener>(listener =>
        {
            if (listener.Name == "AvaloniaControls.Navigation")
                _navigation = listener.Subscribe(new Observer<KeyValuePair<string, object?>>(OnNavigation), "Navigation".Equals);
        }));
        if (mocks != null) mocks.Recorded += OnNetwork;
    }

    public IEnumerable<InspectorActivity> Entries => _entries;
    public event Action<InspectorActivity>? Recorded;

    private void OnNavigation(KeyValuePair<string, object?> entry)
    {
        if (entry.Value is not ValueTuple<Control?, string, string, string, string?, string?, int?> data) return;
        var (origin, source, operation, outcome, requested, destination, depth) = data;
        var time = DateTimeOffset.UtcNow;
        var detail = $"Requested {Label(requested)} | Current {Label(destination)}" + (depth == null ? "" : $" | Depth {depth}");
        Publish(new(time, "Navigation", Label(source), Label(operation), Label(outcome), detail, CorrelationId: Activity.Current?.Id), origin);
    }

    private void OnNetwork(InspectorActivity entry) => Publish(entry, null);

    private void Publish(InspectorActivity entry, Control? origin)
    {
        var belongsToWindow = Dispatcher.UIThread.CheckAccess() && origin != null
            ? InScope(origin) : (bool?)null;
        Dispatcher.UIThread.Post(() =>
        {
            if (_disposed || belongsToWindow == false ||
                (belongsToWindow == null && origin != null && !InScope(origin))) return;
            if (_entries.Count == 100) _entries.Dequeue();
            _entries.Enqueue(entry);
            Recorded?.Invoke(entry);
        });
    }

    private bool InScope(Control source) => ReferenceEquals(source, _window) || source.GetVisualAncestors().Contains(_window);

    private static string Label(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return "(none)";
        var cut = text.IndexOfAny(['?', '#', '\r', '\n']);
        return text[..Math.Min(cut < 0 ? text.Length : cut, 120)];
    }

    public void Dispose()
    {
        _disposed = true;
        _listener.Dispose();
        _navigation?.Dispose();
        if (_mocks != null) _mocks.Recorded -= OnNetwork;
        _entries.Clear();
        Recorded = null;
    }

    private sealed class Observer<T>(Action<T> next) : IObserver<T>
    {
        public void OnNext(T value) => next(value);
        public void OnCompleted() { }
        public void OnError(Exception error) { }
    }
}
