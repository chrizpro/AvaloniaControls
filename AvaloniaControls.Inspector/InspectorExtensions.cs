using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace AvaloniaControls.Inspector;

public static class InspectorExtensions
{
    private static readonly ConditionalWeakTable<Window, Attachment> Attachments = new();

    // Record popups from app start so ones opened before the Inspector window still appear in it.
    static InspectorExtensions() => PopupTracker.Start();

    /// <summary>Enables Ctrl+Shift+F12 on the desktop application's main window.</summary>
    public static AppBuilder UseInspector(this AppBuilder builder, InspectorOptions? options = null) => builder.AfterSetup(b =>
    {
        if (b.Instance?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            desktop.Startup += (_, _) => desktop.MainWindow?.AttachInspector(options);
    });

    /// <summary>Attaches an inspector to a window. Dispose the returned handle to detach it.</summary>
    public static IDisposable AttachInspector(this Window window, InspectorOptions? options = null)
    {
        Dispatcher.UIThread.VerifyAccess();
        ArgumentNullException.ThrowIfNull(window);
        return Attachments.GetValue(window, w => new Attachment(w, options));
    }

    /// <summary>Opens or activates the inspector for this window.</summary>
    public static void OpenInspector(this Window window, InspectorOptions? options = null)
    {
        window.AttachInspector(options);
        Attachments.GetValue(window, w => new Attachment(w, options)).Open();
    }

    private sealed class Attachment : IDisposable
    {
        private readonly Window _owner;
        private readonly InspectorOptions? _options;
        private readonly InspectorMcpEndpoint? _mcp;
        private readonly InspectorActivityJournal _journal;
        private readonly LiveControlInspection _inspection;
        private InspectorWindow? _inspector;
        private bool _disposed;
        public Attachment(Window owner, InspectorOptions? options)
        {
            _owner = owner;
            _options = options;
            _journal = new InspectorActivityJournal(owner, options?.HttpMocks);
            _inspection = new LiveControlInspection(owner, options ?? new InspectorOptions(), _journal);
            try
            {
                if (options?.EnableMcp == true) _mcp = new InspectorMcpEndpoint(_inspection);
            }
            catch
            {
                _journal.Dispose();
                throw;
            }
            owner.AddHandler(InputElement.KeyDownEvent, OnKeyDown, RoutingStrategies.Tunnel, true);
            owner.Closed += OnClosed;
        }
        private void OnKeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyModifiers != (KeyModifiers.Control | KeyModifiers.Shift) || e.Key is not (Key.F12 or Key.C)) return;
            Open();
            // Ctrl+Shift+C starts picking straight from the app, as in browser developer tools.
            if (e.Key == Key.C) _inspector?.TogglePicker();
            e.Handled = true;
        }
        public void Open()
        {
            if (_disposed) return;
            if (_inspector != null) { _inspector.Activate(); return; }
            _inspector = new InspectorWindow(_owner, _options, _journal, diagnostics: _inspection);
            _inspector.Closed += (_, _) => _inspector = null;
            _inspector.Show(_owner);
        }
        private void OnClosed(object? sender, EventArgs e) => Dispose();
        public void Dispose()
        {
            Dispatcher.UIThread.VerifyAccess();
            if (_disposed) return;
            _disposed = true;
            _owner.RemoveHandler(InputElement.KeyDownEvent, OnKeyDown);
            _owner.Closed -= OnClosed;
            _mcp?.Dispose();
            _inspector?.Close();
            _inspector = null;
            _inspection.Dispose();
            _journal.Dispose();
            Attachments.Remove(_owner);
        }
    }
}
