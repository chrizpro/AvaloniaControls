using System.Buffers.Binary;
using System.IO.Pipes;
using System.Text.Json;
using Avalonia.Controls;
using Avalonia.Threading;

namespace AvaloniaControls.Inspector;

/// <summary>A read-only, same-user endpoint for the desktop Inspector's MCP integration.</summary>
internal sealed class InspectorMcpEndpoint : IDisposable
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private static readonly TimeSpan RequestTimeout = TimeSpan.FromSeconds(4);
    private static readonly TimeSpan DispatchTimeout = TimeSpan.FromSeconds(3);
    private const int MaximumRequestBytes = 4096;
    private const int MaximumResponseBytes = 256 * 1024;

    private readonly CancellationTokenSource _shutdown = new();
    private readonly Task _listener;

    public InspectorMcpEndpoint(LiveControlInspection inspection)
    {
        // Open the first instance synchronously so a duplicate endpoint fails at opt-in.
        var pipe = OpenPipe();
        _listener = Task.Run(() => ListenAsync(pipe, inspection, _shutdown.Token));
    }

    private static NamedPipeServerStream OpenPipe() => new(
        $"avalonia-controls-inspector-v1-{Environment.ProcessId}", PipeDirection.InOut, 1,
        PipeTransmissionMode.Byte, PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);

    private static async Task ListenAsync(NamedPipeServerStream pipe, LiveControlInspection inspection, CancellationToken shutdown)
    {
        using (pipe)
        {
            while (!shutdown.IsCancellationRequested)
            {
                try
                {
                    await pipe.WaitForConnectionAsync(shutdown);
                    using var deadline = CancellationTokenSource.CreateLinkedTokenSource(shutdown);
                    deadline.CancelAfter(RequestTimeout);
                    await HandleAsync(pipe, inspection, deadline.Token);
                }
                catch (OperationCanceledException) when (shutdown.IsCancellationRequested) { return; }
                catch (Exception error) when (error is IOException or OperationCanceledException) { }
                finally
                {
                    if (pipe.IsConnected) pipe.Disconnect();
                }
            }
        }
    }

    private static async Task HandleAsync(Stream pipe, LiveControlInspection inspection, CancellationToken cancellationToken)
    {
        var header = new byte[sizeof(int)];
        await pipe.ReadExactlyAsync(header, cancellationToken);
        var length = BinaryPrimitives.ReadInt32LittleEndian(header);
        object response;
        if (length is <= 0 or > MaximumRequestBytes)
            response = LiveControlInspection.Error("invalid_request", "The request must contain 1 to 4096 bytes.");
        else
        {
            var payload = new byte[length];
            await pipe.ReadExactlyAsync(payload, cancellationToken);
            try
            {
                var request = JsonSerializer.Deserialize<LiveControlInspection.Request>(payload, Json);
                using var dispatch = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                dispatch.CancelAfter(DispatchTimeout);
                response = request is null
                    ? LiveControlInspection.Error("invalid_request", "A JSON request object is required.")
                    : await Dispatcher.UIThread.InvokeAsync(() => inspection.Process(request), DispatcherPriority.Background, dispatch.Token);
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                response = LiveControlInspection.Error("inspection_timeout", "The app UI thread was busy. Resume the debugger or wait for the app and retry.");
            }
            catch (JsonException)
            {
                response = LiveControlInspection.Error("invalid_request", "The request is not valid JSON for this endpoint.");
            }
            catch (Exception error) when (error is not OperationCanceledException)
            {
                response = LiveControlInspection.Error("inspection_failed", $"The running app could not provide inspection data ({error.GetType().Name}).");
            }
        }

        var bytes = JsonSerializer.SerializeToUtf8Bytes(response, Json);
        if (bytes.Length > MaximumResponseBytes)
            bytes = JsonSerializer.SerializeToUtf8Bytes(
                LiveControlInspection.Error("response_too_large", "The inspection exceeded the response limit. Use a more specific selector."), Json);
        BinaryPrimitives.WriteInt32LittleEndian(header, bytes.Length);
        await pipe.WriteAsync(header, cancellationToken);
        await pipe.WriteAsync(bytes, cancellationToken);
        await pipe.FlushAsync(cancellationToken);
    }

    public void Dispose()
    {
        _shutdown.Cancel();
        _ = _listener.ContinueWith(task =>
        {
            // Observe any listener failure after shutdown without blocking the UI thread.
            _ = task.Exception;
            _shutdown.Dispose();
        }, TaskScheduler.Default);
    }
}
