namespace AvaloniaControls.Verification;

public sealed record VerificationCase(string Id, string Property, string Kind, string Expectation,
    string Code, Action<object> Apply, Func<object, object?> Read, Func<object>? CreateOverride = null)
{
    public override string ToString() => $"{Property} · {Id.Split('/').Last()} · {Kind}";
}

public sealed record ComponentDefinition(string Name, Type Type, Func<object> Create,
    Func<IEnumerable<VerificationCase>> Cases, Action<object, Action<string>> WireEvents)
{
    public override string ToString() => Name;
}

public sealed record ManualResult(string Component, string Example, string Platform, string Status, string Notes, DateTimeOffset At);
