using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace AvaloniaControls.Docs;

/// <summary>
/// The property reference under each component page: a header and a list of <see cref="ApiRow"/>.
/// </summary>
/// <remarks>
/// Authored by hand in the page markup rather than generated from the library's XML documentation.
/// Generating it would keep the two in step automatically, but it needs the doc XML shipped and
/// parsed at runtime, which is more machinery than three components justify; revisit when the
/// component count makes hand-authoring the real cost.
/// </remarks>
public class ApiTable : ItemsControl;

/// <summary>One property in an <see cref="ApiTable"/>.</summary>
public class ApiRow : TemplatedControl
{
    /// <summary>Defines the <see cref="Member"/> property.</summary>
    public static readonly StyledProperty<string?> MemberProperty =
        AvaloniaProperty.Register<ApiRow, string?>(nameof(Member));

    /// <summary>Defines the <see cref="Type"/> property.</summary>
    public static readonly StyledProperty<string?> TypeProperty =
        AvaloniaProperty.Register<ApiRow, string?>(nameof(Type));

    /// <summary>Defines the <see cref="Default"/> property.</summary>
    public static readonly StyledProperty<string?> DefaultProperty =
        AvaloniaProperty.Register<ApiRow, string?>(nameof(Default));

    /// <summary>Defines the <see cref="Summary"/> property.</summary>
    public static readonly StyledProperty<string?> SummaryProperty =
        AvaloniaProperty.Register<ApiRow, string?>(nameof(Summary));

    /// <summary>The property name. Not called Name, which is already the element identifier.</summary>
    public string? Member
    {
        get => GetValue(MemberProperty);
        set => SetValue(MemberProperty, value);
    }

    /// <summary>The declared type, written the way it appears in C#.</summary>
    public string? Type
    {
        get => GetValue(TypeProperty);
        set => SetValue(TypeProperty, value);
    }

    /// <summary>The default value.</summary>
    public string? Default
    {
        get => GetValue(DefaultProperty);
        set => SetValue(DefaultProperty, value);
    }

    /// <summary>What the property does.</summary>
    public string? Summary
    {
        get => GetValue(SummaryProperty);
        set => SetValue(SummaryProperty, value);
    }
}
