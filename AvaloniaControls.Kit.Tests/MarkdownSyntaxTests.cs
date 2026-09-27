using AvaloniaControls.Kit.Text;
using Xunit;

namespace AvaloniaControls.Kit.Tests;

/// <summary>
/// The formatting engine behind the editor's toolbar and shortcuts.
/// </summary>
/// <remarks>
/// Plain xUnit facts with no Avalonia at all: the whole point of keeping this logic out of the
/// control is that the cases which actually go wrong — toggling a marker back off, an empty
/// selection, several lines at once — can be pinned down without a UI in the way.
/// </remarks>
public class MarkdownSyntaxTests
{
    [Fact]
    public void Wrapping_a_selection_puts_the_markers_around_it_and_keeps_it_selected()
    {
        var edit = MarkdownSyntax.ToggleWrap("make this bold", 5, 4, "**");

        Assert.Equal("make **this** bold", edit.Text);
        Assert.Equal("this", edit.Text.Substring(edit.SelectionStart, edit.SelectionLength));
    }

    [Fact]
    public void Wrapping_an_already_wrapped_selection_takes_the_markers_off()
    {
        var edit = MarkdownSyntax.ToggleWrap("make **this** bold", 5, 8, "**");

        Assert.Equal("make this bold", edit.Text);
        Assert.Equal("this", edit.Text.Substring(edit.SelectionStart, edit.SelectionLength));
    }

    /// <summary>
    /// Double-clicking a word inside <c>**bold**</c> selects only the word, not the markers. Pressing
    /// bold again has to notice them anyway, or the button stops being a toggle.
    /// </summary>
    [Fact]
    public void Markers_just_outside_the_selection_still_count_as_wrapped()
    {
        var edit = MarkdownSyntax.ToggleWrap("make **this** bold", 7, 4, "**");

        Assert.Equal("make this bold", edit.Text);
        Assert.Equal("this", edit.Text.Substring(edit.SelectionStart, edit.SelectionLength));
    }

    [Fact]
    public void An_empty_selection_takes_the_word_under_the_caret()
    {
        var edit = MarkdownSyntax.ToggleWrap("make this bold", 7, 0, "*");

        Assert.Equal("make *this* bold", edit.Text);
    }

    [Fact]
    public void An_empty_document_gets_markers_with_the_caret_between_them()
    {
        var edit = MarkdownSyntax.ToggleWrap(string.Empty, 0, 0, "**");

        Assert.Equal("****", edit.Text);
        Assert.Equal(2, edit.SelectionStart);
        Assert.Equal(0, edit.SelectionLength);
    }

    [Fact]
    public void A_prefix_applies_to_every_line_the_selection_touches()
    {
        var edit = MarkdownSyntax.TogglePrefix("one\ntwo\nthree", 1, 6, "- ");

        Assert.Equal("- one\n- two\nthree", edit.Text);
    }

    [Fact]
    public void A_prefix_comes_off_only_when_every_line_has_it()
    {
        var mixed = MarkdownSyntax.TogglePrefix("- one\ntwo", 0, 9, "- ");
        Assert.Equal("- - one\n- two", mixed.Text);

        var all = MarkdownSyntax.TogglePrefix("- one\n- two", 0, 11, "- ");
        Assert.Equal("one\ntwo", all.Text);
    }

    [Fact]
    public void Numbering_counts_from_one_and_comes_off_again()
    {
        var numbered = MarkdownSyntax.ToggleOrderedList("one\ntwo\nthree", 0, 13);
        Assert.Equal("1. one\n2. two\n3. three", numbered.Text);

        var plain = MarkdownSyntax.ToggleOrderedList(numbered.Text, 0, numbered.Text.Length);
        Assert.Equal("one\ntwo\nthree", plain.Text);
    }

    [Fact]
    public void A_link_keeps_the_selection_as_its_label_and_parks_the_caret_in_the_target()
    {
        var edit = MarkdownSyntax.InsertLink("see the docs", 8, 4);

        Assert.Equal("see the [docs]()", edit.Text);
        Assert.Equal(0, edit.SelectionLength);
        Assert.Equal("[docs](", edit.Text[8..edit.SelectionStart]);
    }

    [Fact]
    public void A_link_with_a_url_selects_the_whole_thing()
    {
        var edit = MarkdownSyntax.InsertLink("see the docs", 8, 4, "https://example.com");

        Assert.Equal("see the [docs](https://example.com)", edit.Text);
        Assert.Equal("[docs](https://example.com)", edit.Text.Substring(edit.SelectionStart, edit.SelectionLength));
    }

    /// <summary>
    /// The caller is a text box whose selection moves on its own, so a stale or nonsensical range
    /// has to be survivable rather than fatal.
    /// </summary>
    [Theory]
    [InlineData(-5, 2)]
    [InlineData(0, 999)]
    [InlineData(99, 99)]
    public void An_impossible_selection_is_clamped_rather_than_thrown(int start, int length)
    {
        var edit = MarkdownSyntax.ToggleWrap("hello", start, length, "**");

        Assert.NotNull(edit.Text);
        Assert.InRange(edit.SelectionStart, 0, edit.Text.Length);
        Assert.InRange(edit.SelectionStart + edit.SelectionLength, 0, edit.Text.Length);
    }

    [Fact]
    public void Null_text_is_treated_as_empty()
    {
        Assert.Equal("****", MarkdownSyntax.ToggleWrap(null, 0, 0, "**").Text);
        Assert.Equal("- ", MarkdownSyntax.TogglePrefix(null, 0, 0, "- ").Text);
        Assert.Equal("1. ", MarkdownSyntax.ToggleOrderedList(null, 0, 0).Text);
    }
}
