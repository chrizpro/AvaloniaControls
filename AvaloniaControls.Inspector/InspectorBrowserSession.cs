using System.Text.Json;
using Avalonia.Controls;
using Avalonia.Threading;

namespace AvaloniaControls.Inspector;

/// <summary>Opt-in inspection session for a single-view host such as an Avalonia browser debug build.</summary>
public sealed class InspectorBrowserSession : IDisposable
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private readonly InspectorActivityJournal _journal;
    private readonly LiveControlInspection _inspection;
    private bool _disposed;

    public InspectorBrowserSession(Control root, InspectorOptions? options = null)
    {
        Dispatcher.UIThread.VerifyAccess();
        _journal = new InspectorActivityJournal(root, options?.HttpMocks);
        _inspection = new LiveControlInspection(root, options ?? new InspectorOptions(), _journal);
    }

    public string Request(string json)
    {
        Dispatcher.UIThread.VerifyAccess();
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (json.Length > 4096)
            return Write(LiveControlInspection.Error("invalid_request", "The request exceeds 4096 characters."));
        try
        {
            var request = JsonSerializer.Deserialize<LiveControlInspection.Request>(json, Json);
            return Write(request == null
                ? LiveControlInspection.Error("invalid_request", "Supply a JSON request object.")
                : _inspection.Process(request));
        }
        catch (JsonException)
        {
            return Write(LiveControlInspection.Error("invalid_request", "The request is not valid Inspector JSON."));
        }
        catch (Exception error)
        {
            return Write(LiveControlInspection.Error("inspection_failed", $"Browser inspection could not complete ({error.GetType().Name})."));
        }
    }

    private static string Write(object response)
    {
        var json = JsonSerializer.Serialize(response, Json);
        return json.Length <= 256 * 1024 ? json : JsonSerializer.Serialize(
            LiveControlInspection.Error("response_too_large", "Read the recording in pages instead."), Json);
    }

    public void Dispose()
    {
        Dispatcher.UIThread.VerifyAccess();
        if (_disposed) return;
        _disposed = true;
        _inspection.Dispose();
        _journal.Dispose();
    }
}
