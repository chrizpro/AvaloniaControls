using System.ComponentModel;

namespace AvaloniaControls.Inspector;

public sealed class InspectionWatch : INotifyPropertyChanged
{
    internal InspectionWatch(string source, string property, string value)
    {
        Source = source;
        Property = property;
        Value = value;
    }

    public string Source { get; }
    public string Property { get; }
    public string Value { get; private set; }
    public string? PreviousValue { get; private set; }
    public string Display => $"{Source}.{Property}   {(PreviousValue == null ? "" : PreviousValue + " → ")}{Value}";
    public event PropertyChangedEventHandler? PropertyChanged;

    internal bool Update(string value)
    {
        if (value == Value) return false;
        PreviousValue = Value;
        Value = value;
        PropertyChanged?.Invoke(this, new(nameof(Display)));
        return true;
    }
}
