using System;
using AvaloniaControls.Docs;
using AvaloniaControls.Kit.Controls;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaControls.ViewModels.Docs;

/// <summary>Which slice of the RichTextEditor surface an embedded example puts knobs on.</summary>
public enum RichTextExample
{
    /// <summary>Every property. The standalone playground uses this.</summary>
    All,

    /// <summary>Editing, the toolbar and the shortcuts.</summary>
    Editing,

    /// <summary>Which panes are shown.</summary>
    Modes,

    /// <summary>Which buttons the toolbar offers.</summary>
    Tools,
}

/// <summary>Drives every RichTextEditor example.</summary>
public partial class RichTextEditorPageViewModel : ViewModelBase
{
    private const string Sample = "# Release notes\n\nThe **sheet** now closes when you *drag it down*.\n\n- Pointer-agnostic drag\n- `IsOpen` binds two-way\n\n> Try the toolbar, or Ctrl+B.";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private string _text = Sample;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private RichTextEditorMode _mode = RichTextEditorMode.Split;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private string _label = "Release notes";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private string _helperText = "Markdown. The preview follows a moment after you stop typing.";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _showToolbar = true;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    private bool _isReadOnly;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Xaml))]
    [NotifyPropertyChangedFor(nameof(Tools))]
    private bool _includeBlockTools = true;

    /// <summary>Creates a view model showing the editors for one example.</summary>
    public RichTextEditorPageViewModel(RichTextExample example = RichTextExample.All)
    {
        Example = example;

        // Every example keeps the preview on. Watching a word go bold is the whole demonstration;
        // watching two asterisks appear is not.
        if (example == RichTextExample.Tools)
        {
            HelperText = "Turn the block tools off for a comment box.";
        }
    }

    /// <summary>Which example this instance is driving.</summary>
    public RichTextExample Example { get; }

    public RichTextEditorMode[] Modes { get; } = Enum.GetValues<RichTextEditorMode>();

    /// <summary>Inline tools only, or everything. A comment box rarely needs a heading button.</summary>
    public RichTextTools Tools => IncludeBlockTools
        ? RichTextTools.All
        : RichTextTools.Bold | RichTextTools.Italic | RichTextTools.Code | RichTextTools.Link;

    // One flag per editor group, so the view can show a focused set of rows without a converter.
    public bool ShowEditingRows => Example is RichTextExample.All or RichTextExample.Editing;

    public bool ShowModeRows => Example is RichTextExample.All or RichTextExample.Modes;

    public bool ShowToolRows => Example is RichTextExample.All or RichTextExample.Tools;

    public string Xaml => new XamlSnippet("kit:RichTextEditor")
        .Attr("Label", Label)
        .Attr("Text", "{Binding Notes}")
        .Attr("Mode", Mode, RichTextEditorMode.Split)
        .Attr("Tools", IncludeBlockTools ? null : "Bold,Italic,Code,Link")
        .Attr("HelperText", HelperText)
        .Attr("ShowToolbar", ShowToolbar, true)
        .Flag("IsReadOnly", IsReadOnly)
        .ToString();
}
