using System.Diagnostics;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AvaloniaControls.Inspector;

/// <summary>Exact-match JSON fixtures and request observations for opted-in HttpClients.</summary>
public sealed class InspectorHttpMocks
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
    };

    private sealed record Rule(string? Url, string Method = "GET", int Status = 200, JsonElement Body = default,
        int DelayMs = 0, bool Timeout = false, Step?[]? Sequence = null);
    private sealed record Step(int Status = 200, JsonElement Body = default, int DelayMs = 0, bool Timeout = false);
    private sealed record Response(HttpStatusCode Status, string? Body, int DelayMs, bool Timeout);
    private sealed class Scenario(Response[] steps)
    {
        private int _next;
        public Response Take()
        {
            while (true)
            {
                var index = Volatile.Read(ref _next);
                if (index == steps.Length - 1) return steps[index];
                if (Interlocked.CompareExchange(ref _next, index + 1, index) == index) return steps[index];
            }
        }
    }
    private sealed record RuleSet(string Json, Dictionary<(string Method, string Url), Scenario> Responses);

    private long _nextRequestId;
    private RuleSet _rules = new("[]", new());
    internal event Action<InspectorActivity>? Recorded;

    /// <summary>The currently applied JSON fixture definitions.</summary>
    public string RulesJson => Volatile.Read(ref _rules).Json;

    /// <summary>Validates and atomically replaces the active fixture definitions.</summary>
    public int SetRules(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        if (json.Length > 256 * 1024) throw new ArgumentException("Keep the rule document under 256 KiB of text.");
        var rules = JsonSerializer.Deserialize<Rule?[]>(json, Json);
        if (rules == null || rules.Length > 100) throw new ArgumentException("Supply an array of up to 100 rules.");

        var responses = new Dictionary<(string Method, string Url), Scenario>();
        for (var index = 0; index < rules.Length; index++)
        {
            var rule = rules[index];
            var label = $"Rule {index + 1}";
            if (rule == null || !Uri.TryCreate(rule.Url, UriKind.Absolute, out var uri) ||
                uri.Scheme is not ("http" or "https") || uri.UserInfo.Length != 0 || uri.Fragment.Length != 0)
                throw new ArgumentException($"{label} needs an absolute HTTP or HTTPS URL without credentials or a fragment.");
            if (string.IsNullOrWhiteSpace(rule.Method)) throw new ArgumentException($"{label} needs an HTTP method.");
            var method = new HttpMethod(rule.Method.Trim()).Method.ToUpperInvariant();
            var steps = rule.Sequence;
            if (steps is { Length: < 1 or > 32 })
                throw new ArgumentException($"{label} needs between 1 and 32 sequence steps.");
            if (steps != null && (rule.Status != 200 || rule.Body.ValueKind != JsonValueKind.Undefined ||
                rule.DelayMs != 0 || rule.Timeout))
                throw new ArgumentException($"{label} must put response settings inside its sequence steps.");
            steps ??= [new Step(rule.Status, rule.Body, rule.DelayMs, rule.Timeout)];
            var fixtures = steps.Select((step, number) => ValidateStep(step, method, $"{label}, step {number + 1}")).ToArray();
            if (!responses.TryAdd((method, MatchUrl(uri)), new Scenario(fixtures)))
                throw new ArgumentException($"{label} duplicates an earlier method and URL.");
        }

        Volatile.Write(ref _rules, new RuleSet(json, responses));
        return responses.Count;
    }

    private static Response ValidateStep(Step? step, string method, string label)
    {
        if (step == null || step.Status is < 200 or > 599 || step.DelayMs is < 0 or > 60_000)
            throw new ArgumentException($"{label} needs a status from 200 to 599 and a delay from 0 to 60000 milliseconds.");
        var body = step.Body.ValueKind == JsonValueKind.Undefined ? null : step.Body.GetRawText();
        if (body != null && (step.Status is 204 or 205 or 304 || method == "HEAD" || step.Timeout))
            throw new ArgumentException($"{label} cannot include a body for HEAD, a bodyless status, or a timeout.");
        return new((HttpStatusCode)step.Status, body, step.DelayMs, step.Timeout);
    }

    /// <summary>Wraps a handler for a debug client. Unmatched requests are forwarded to the inner handler.</summary>
    public DelegatingHandler CreateHandler(HttpMessageHandler? innerHandler = null) =>
        new MockHandler(this) { InnerHandler = innerHandler ?? new HttpClientHandler() };

    private static string MatchUrl(Uri uri) => uri.GetComponents(UriComponents.HttpRequestUrl, UriFormat.UriEscaped);

    private sealed class MockHandler(InspectorHttpMocks owner) : DelegatingHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            SendCore(request, useAsync: true, cancellationToken).AsTask();

        protected override HttpResponseMessage Send(HttpRequestMessage request, CancellationToken cancellationToken) =>
            SendCore(request, useAsync: false, cancellationToken).GetAwaiter().GetResult();

        private async ValueTask<HttpResponseMessage> SendCore(HttpRequestMessage request, bool useAsync, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var start = Stopwatch.GetTimestamp();
            var method = request.Method.Method.ToUpperInvariant();
            var uri = request.RequestUri;
            var requestId = Interlocked.Increment(ref owner._nextRequestId);
            Record("Pending");
            Response? fixture = null;
            if (uri?.IsAbsoluteUri == true &&
                Volatile.Read(ref owner._rules).Responses.TryGetValue((method, MatchUrl(uri)), out var scenario))
                fixture = scenario.Take();

            try
            {
                HttpResponseMessage response;
                if (fixture is null)
                    response = useAsync
                        ? await base.SendAsync(request, cancellationToken).ConfigureAwait(false)
                        : base.Send(request, cancellationToken);
                else
                {
                    if (fixture.DelayMs > 0)
                    {
                        if (useAsync)
                            await Task.Delay(fixture.DelayMs, cancellationToken).ConfigureAwait(false);
                        else if (cancellationToken.WaitHandle.WaitOne(fixture.DelayMs))
                            cancellationToken.ThrowIfCancellationRequested();
                    }
                    if (fixture.Timeout)
                    {
                        Record("Mocked timeout");
                        throw new TaskCanceledException("Inspector fixture simulated a timeout.", new TimeoutException(), cancellationToken);
                    }
                    response = new HttpResponseMessage(fixture.Status) { RequestMessage = request };
                    if (fixture.Body != null) response.Content = new StringContent(fixture.Body, Encoding.UTF8, "application/json");
                }
                Record(fixture == null ? "Forwarded" : "Mocked", ((int)response.StatusCode).ToString(), (int)response.StatusCode);
                return response;
            }
            catch (TaskCanceledException error) when (fixture?.Timeout == true && error.InnerException is TimeoutException)
            {
                throw;
            }
            catch (OperationCanceledException)
            {
                Record("Canceled", null);
                throw;
            }
            catch (Exception error)
            {
                Record("Failed", error is HttpRequestException http ? http.HttpRequestError.ToString() : error.GetType().Name);
                throw;
            }

            void Record(string outcome, string? result = null, int? statusCode = null)
            {
                var destination = uri?.IsAbsoluteUri == true
                    ? uri.GetComponents(UriComponents.SchemeAndServer | UriComponents.Path, UriFormat.UriEscaped) : "Relative URL";
                owner.Recorded?.Invoke(new(DateTimeOffset.UtcNow, "Network",
                    destination.Length > 512 ? destination[..512] : destination, method,
                    outcome, result, outcome == "Pending" ? null : Stopwatch.GetElapsedTime(start).TotalMilliseconds, requestId, statusCode, Activity.Current?.Id));
            }
        }
    }
}
