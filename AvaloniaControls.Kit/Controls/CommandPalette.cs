using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Globalization;
using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace AvaloniaControls.Kit.Controls;

/// <summary>An action or navigation entry. Supply Command or ExecuteAsync; hosts choose opening shortcuts.</summary>
public sealed record CommandEntry(object Key, string Label, ICommand? Command = null, object? Parameter = null, string? Group = null, string? Keywords = null, Func<object?, CancellationToken, Task>? ExecuteAsync = null, Func<bool>? CanExecute = null);
/// <summary>Provides command entry event args.</summary>
public sealed class CommandEntryEventArgs(CommandEntry entry) : EventArgs
{
    /// <summary>Provides entry.</summary>
    public CommandEntry Entry { get; } = entry;
}
/// <summary>Search/rank grouped commands, execute with policies, and compose with the existing modal dialog.</summary>
public class CommandPalette : UserControl
{
    /// <summary>Identifies query text property.</summary>
    public static readonly StyledProperty<string> QueryTextProperty = AvaloniaProperty.Register<CommandPalette, string>(nameof(QueryText), "", defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);
    /// <summary>Provides query text.</summary>
    public string QueryText { get => GetValue(QueryTextProperty); set => SetValue(QueryTextProperty, value); }
    /// <summary>Provides commands.</summary>
    public ObservableCollection<CommandEntry> Commands { get; } = [];
    /// <summary>Provides score.</summary>
    public Func<CommandEntry, string, double>? Score { get; set; }
    /// <summary>Provides command palette.</summary>
    public event EventHandler<CommandEntryEventArgs>? Executed;
    /// <summary>Provides command palette.</summary>
    public event EventHandler? CloseRequested;
    /// <summary>Provides is executing.</summary>
    public bool IsExecuting { get; private set; }
    /// <summary>Provides error.</summary>
    public string? Error { get; private set; }
    private readonly TextField _query = new() { Watermark = "Search actions and pages", IsClearable = true };
    private readonly List _results = new() { MinHeight = 160, MaxHeight = 400 };
    private readonly TextBlock _status = new() { TextWrapping = Avalonia.Media.TextWrapping.Wrap };
    private readonly HashSet<ICommand> _observedCommands = [];
    private CancellationTokenSource? _execution;
    private long _version;
    private bool _watching, _syncing;
    private sealed record Result(CommandEntry? Entry, string Group);
    /// <summary>Provides command palette.</summary>
    public CommandPalette()
    {
        var body = new StackPanel { Spacing = 8 }; body.Children.Add(_query); body.Children.Add(_results); body.Children.Add(_status); Content = body;
        _query.PropertyChanged += (_, e) => { if (!_syncing && e.Property == TextField.TextProperty) SetCurrentValue(QueryTextProperty, _query.Text ?? ""); };
        Commands.CollectionChanged += (_, _) => { ObserveCommands(); RefreshResults(); };
        _results.ItemTemplate = new FuncDataTemplate<Result>((result, _) => result?.Entry is { } entry ? new TextBlock { Text = entry.Label, Margin = new Thickness(6), TextWrapping = Avalonia.Media.TextWrapping.Wrap } : new TextBlock { Text = result?.Group, FontWeight = Avalonia.Media.FontWeight.SemiBold, Margin = new Thickness(6, 10, 6, 2) });
        _results.ContainerPrepared += (_, args) => { if (_results.Items[args.Index] is Result row) args.Container.IsEnabled = row.Entry is { } entry && Available(entry); };
        _results.DoubleTapped += async (_, _) => { if (_results.SelectedItem is Result { Entry: { } entry }) await ExecuteAsync(entry); };
        AddHandler(KeyDownEvent, KeyPressed, RoutingStrategies.Tunnel);
        Avalonia.Automation.AutomationProperties.SetName(_query, "Search commands");
        Avalonia.Automation.AutomationProperties.SetLiveSetting(_status, Avalonia.Automation.AutomationLiveSetting.Polite);
        RefreshResults();
    }
    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    { base.OnPropertyChanged(change); if (change.Property == QueryTextProperty) { _syncing = true; try { _query.Text = QueryText; } finally { _syncing = false; } RefreshResults(); } }
    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) { base.OnAttachedToVisualTree(e); _watching = true; ObserveCommands(); RefreshResults(); }
    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) { _watching = false; ObserveCommands(); CancelExecution(); base.OnDetachedFromVisualTree(e); }
    private void ObserveCommands()
    {
        foreach (var command in _observedCommands) command.CanExecuteChanged -= PolicyChanged; _observedCommands.Clear();
        if (!_watching) return;
        foreach (var entry in Commands) if (entry.Command is { } command && _observedCommands.Add(command)) command.CanExecuteChanged += PolicyChanged;
    }
    private void PolicyChanged(object? sender, EventArgs e)
    { if (Dispatcher.UIThread.CheckAccess()) RefreshResults(); else Dispatcher.UIThread.Post(RefreshResults); }
    private bool Available(CommandEntry entry) => !IsExecuting && (entry.Command is not null || entry.ExecuteAsync is not null) && (entry.CanExecute?.Invoke() ?? true) && (entry.Command?.CanExecute(entry.Parameter) ?? true);
    /// <summary>Provides refresh results.</summary>
    public void RefreshResults()
    {
        var key = (_results.SelectedItem as Result)?.Entry?.Key;
        var ranked = Commands.Select((entry, index) => (Entry: entry, Score: Score?.Invoke(entry, QueryText) ?? DefaultScore(entry, QueryText), Index: index)).Where(row => row.Score > 0).OrderByDescending(row => row.Score).ThenBy(row => row.Index).ToArray();
        var rows = new List<Result>();
        foreach (var group in ranked.GroupBy(row => row.Entry.Group ?? ""))
        { if (group.Key.Length > 0) rows.Add(new(null, group.Key)); rows.AddRange(group.Select(row => new Result(row.Entry, group.Key))); }
        _results.ItemsSource = rows;
        _results.SelectedItem = rows.FirstOrDefault(row => row.Entry is { } entry && Equals(entry.Key, key) && Available(entry)) ?? rows.FirstOrDefault(row => row.Entry is { } entry && Available(entry));
        _status.Text = IsExecuting ? "Running…" : Error ?? (ranked.Length == 0 ? "No commands match." : $"{ranked.Length} commands · arrows navigate, Enter runs, Escape closes");
    }
    private static string Fold(string text) => string.Concat(text.Normalize(NormalizationForm.FormD).Where(character => CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)).Normalize(NormalizationForm.FormC).ToUpperInvariant();
    /// <summary>Provides default score.</summary>
    public static double DefaultScore(CommandEntry entry, string query)
    {
        if (string.IsNullOrWhiteSpace(query)) return 1;
        var text = Fold(entry.Label + " " + entry.Keywords); var needle = Fold(query.Trim());
        if (text.StartsWith(needle, StringComparison.Ordinal)) return 300;
        if (text.Contains(needle, StringComparison.Ordinal)) return 200;
        var position = 0; var gaps = 0;
        foreach (var character in needle) { var match = text.IndexOf(character, position); if (match < 0) return 0; gaps += match - position; position = match + 1; }
        return 100d / (1 + gaps);
    }
    /// <summary>Provides execute async.</summary>
    public async Task<bool> ExecuteAsync(CommandEntry entry)
    {
        if (!IsEffectivelyEnabled || !Commands.Contains(entry) || !Available(entry)) return false;
        _execution?.Dispose(); var token = (_execution = new()).Token; var version = ++_version; IsExecuting = true; Error = null; RefreshResults();
        try
        {
            if (entry.ExecuteAsync is { } action) await action(entry.Parameter, token); else entry.Command!.Execute(entry.Parameter);
            if (version != _version || token.IsCancellationRequested) return false;
            Executed?.Invoke(this, new(entry)); return true;
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { return false; }
        catch (Exception error) { if (version == _version) Error = error.Message; return false; }
        finally { if (version == _version) { IsExecuting = false; RefreshResults(); } }
    }
    /// <summary>Provides cancel execution.</summary>
    public void CancelExecution() { ++_version; _execution?.Cancel(); IsExecuting = false; RefreshResults(); }
    /// <summary>Provides focus query.</summary>
    public void FocusQuery() => Dispatcher.UIThread.Post(() => _query.Focus(), DispatcherPriority.Loaded);
    /// <summary>Add the returned dialog to the host visual tree; Open/Close retain the existing dialog focus contract.</summary>
    public Dialog CreateDialog(string title = "Commands")
    {
        var dialog = new Dialog { Title = title, Content = this };
        dialog.Opened += (_, _) => FocusQuery(); dialog.Closing += (_, _) => CancelExecution();
        Executed += (_, _) => dialog.Close(); CloseRequested += (_, _) => dialog.Close(DialogCloseReason.EscapeKey); return dialog;
    }
    private async void KeyPressed(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape) { CancelExecution(); CloseRequested?.Invoke(this, EventArgs.Empty); e.Handled = true; }
        else if (e.Key == Key.Enter) { e.Handled = true; if (_results.SelectedItem is Result { Entry: { } entry }) await ExecuteAsync(entry); }
        else if (e.Key is Key.Down or Key.Up or Key.Home or Key.End)
        {
            if (e.Key is Key.Home or Key.End && _query.IsKeyboardFocusWithin) return;
            e.Handled = true; var step = e.Key is Key.Up or Key.End ? -1 : 1;
            var index = e.Key == Key.Home ? -1 : e.Key == Key.End ? _results.ItemCount : _results.SelectedIndex;
            for (index += step; index >= 0 && index < _results.ItemCount; index += step)
                if (_results.Items[index] is Result { Entry: { } entry } row && Available(entry)) { _results.SelectedItem = row; _results.ScrollIntoView(row); break; }
        }
    }
}
