using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace AvaloniaControls.Docs;

/// <summary>
/// Builds the XAML shown under a playground preview.
/// </summary>
/// <remarks>
/// Deliberately hand-fed rather than reflected off the control's <c>AvaloniaProperty</c>
/// registrations. Reflecting would be shorter, but the docs site publishes to WebAssembly trimmed,
/// and property discovery by reflection is exactly the kind of thing trimming removes - the failure
/// would only appear on the deployed site. Each playground view model states its own attributes, so
/// everything here survives trimming.
/// <para>
/// Only attributes that differ from the control's default are emitted, so the snippet reads like
/// something a person would actually write.
/// </para>
/// </remarks>
public sealed class XamlSnippet(string element)
{
    private readonly List<(string Name, string Value)> _attributes = [];
    private readonly List<string> _children = [];

    /// <summary>Adds an attribute unless the value equals the control's default for it.</summary>
    public XamlSnippet Attr<T>(string name, T value, T defaultValue)
    {
        if (!EqualityComparer<T>.Default.Equals(value, defaultValue))
        {
            _attributes.Add((name, Format(value)));
        }

        return this;
    }

    /// <summary>Adds an attribute unless the string is null or empty.</summary>
    public XamlSnippet Attr(string name, string? value)
    {
        if (!string.IsNullOrEmpty(value))
        {
            _attributes.Add((name, Escape(value)));
        }

        return this;
    }

    /// <summary>Adds a boolean attribute only when it is set, the way a flag is usually written.</summary>
    public XamlSnippet Flag(string name, bool value)
    {
        if (value)
        {
            _attributes.Add((name, "True"));
        }

        return this;
    }

    /// <summary>Adds a nested property element, for example an action strip or expanded content.</summary>
    public XamlSnippet Slot(string property, params string[] lines)
    {
        if (lines.Length == 0)
        {
            return this;
        }

        _children.Add($"<{element}.{property}>");
        _children.AddRange(lines.Select(line => "    " + line));
        _children.Add($"</{element}.{property}>");
        return this;
    }

    /// <summary>Adds raw child markup.</summary>
    public XamlSnippet Child(params string[] lines)
    {
        _children.AddRange(lines);
        return this;
    }

    /// <summary>Renders the snippet.</summary>
    public override string ToString()
    {
        var builder = new StringBuilder();

        if (_attributes.Count == 0)
        {
            builder.Append('<').Append(element);
        }
        else if (_attributes.Count == 1)
        {
            builder.Append('<').Append(element).Append(' ')
                .Append(_attributes[0].Name).Append("=\"").Append(_attributes[0].Value).Append('"');
        }
        else
        {
            // One attribute per line, aligned under the first, which is how these read in a real file.
            var indent = new string(' ', element.Length + 2);
            builder.Append('<').Append(element);

            for (var i = 0; i < _attributes.Count; i++)
            {
                builder.Append(i == 0 ? " " : "\n" + indent)
                    .Append(_attributes[i].Name).Append("=\"").Append(_attributes[i].Value).Append('"');
            }
        }

        if (_children.Count == 0)
        {
            return builder.Append(" />").ToString();
        }

        builder.Append(">\n");

        foreach (var child in _children)
        {
            builder.Append("    ").Append(child).Append('\n');
        }

        return builder.Append("</").Append(element).Append('>').ToString();
    }

    private static string Format<T>(T value) => value switch
    {
        null => string.Empty,
        bool b => b ? "True" : "False",
        double d => d.ToString("0.##", CultureInfo.InvariantCulture),
        string s => Escape(s),
        _ => value.ToString() ?? string.Empty,
    };

    private static string Escape(string value) => value
        .Replace("&", "&amp;")
        .Replace("<", "&lt;")
        .Replace(">", "&gt;")
        .Replace("\"", "&quot;");
}
