using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Threading;

namespace AvaloniaControls.Docs;

/// <summary>
/// The code box under every example: a label, the code, and a button that copies it.
/// </summary>
/// <remarks>
/// One control so every example, whether its markup follows the options or is written once, has the same
/// box in the same place.
/// </remarks>
[TemplatePart("PART_CopyButton", typeof(Button))]
[PseudoClasses(":copied")]
public class CodePanel : TemplatedControl
{
    /// <summary>Defines the <see cref="Code"/> property.</summary>
    public static readonly StyledProperty<string?> CodeProperty =
        AvaloniaProperty.Register<CodePanel, string?>(nameof(Code));

    /// <summary>Defines the <see cref="Title"/> property.</summary>
    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<CodePanel, string>(nameof(Title), "XAML");

    private Button? _copy;

    /// <summary>The code to show and copy.</summary>
    public string? Code { get => GetValue(CodeProperty); set => SetValue(CodeProperty, value); }

    /// <summary>The small label above the code.</summary>
    public string Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_copy is not null) _copy.Click -= OnCopyClick;
        base.OnApplyTemplate(e);
        _copy = e.NameScope.Find<Button>("PART_CopyButton");
        if (_copy is not null) _copy.Click += OnCopyClick;
    }

    private async void OnCopyClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e) => await CopyAsync();

    private async Task CopyAsync()
    {
        var clipboard = TopLevel.GetTopLevel(this)?.Clipboard;
        if (clipboard is null || string.IsNullOrEmpty(Code)) return;

        await clipboard.SetTextAsync(Code);

        // Confirm in place. A toast would be more machinery than a copy button deserves.
        PseudoClasses.Set(":copied", true);
        await Task.Delay(TimeSpan.FromSeconds(1.6));
        Dispatcher.UIThread.Post(() => PseudoClasses.Set(":copied", false));
    }
}
