using AvaloniaControls.Docs;

namespace AvaloniaControls.ViewModels.Docs;

/// <summary>Live examples for Phase 2 feedback and list primitives.</summary>
public class FeedbackPageViewModel : ViewModelBase
{
    /// <summary>The illustrative markup shown below the live preview.</summary>
    public string Xaml => new XamlSnippet("kit:ListItem")
        .Attr("SupportingText", "Manage alerts and notification preferences.")
        .Attr("TrailingContent", "›")
        .Child("Notifications")
        .ToString();
}

