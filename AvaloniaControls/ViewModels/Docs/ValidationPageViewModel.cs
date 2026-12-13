using AvaloniaControls.Kit.Validation;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaControls.ViewModels.Docs;

public enum ValidationExample { All, Form, Modes }

public partial class ValidationPageViewModel : ViewModelBase
{
    public ValidationPageViewModel(ValidationExample example = ValidationExample.All) => Example = example;

    public ValidationExample Example { get; }
    public bool ShowForm => Example is ValidationExample.All or ValidationExample.Form;
    public bool ShowModes => Example is ValidationExample.All or ValidationExample.Modes;

    public string Heading => Example switch
    {
        ValidationExample.Form => "A validated form",
        ValidationExample.Modes => "Interaction modes",
        _ => "Validation",
    };

    public ValidationMode[] Modes { get; } = Enum.GetValues<ValidationMode>();
    public string[] Countries { get; } = ["Ireland", "Norway", "Portugal", "Spain", "United Kingdom"];

    [ObservableProperty] private ValidationMode _mode = ValidationMode.Eager;
    [ObservableProperty] private string _status = "Fill the form in and press Create account.";

    /// <summary>The rule the username field checks asynchronously: a pretend server that knows three names.</summary>
    public static async Task<bool> IsUsernameFreeAsync(object? value, CancellationToken cancellation)
    {
        await Task.Delay(600, cancellation);
        return value is not string name || !new[] { "ada", "admin", "grace" }.Contains(name.Trim(), StringComparer.OrdinalIgnoreCase);
    }

    [RelayCommand]
    private void CreateAccount() => Status = $"Account created at {DateTime.Now:HH:mm:ss}.";
}
