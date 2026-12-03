using Daydreamer.Core.Editing;

namespace Daydreamer.Core.Tests;

public class TextCasingTests
{
    [Theory]
    [InlineData("quiet street", "QUIET STREET", "quiet street")]
    [InlineData("KRAKOOM", "KRAKOOM", "krakoom")]
    [InlineData("don’t", "DON’T", "don’t")]
    public void Case_is_changed_but_the_words_are_kept(string text, string upper, string lower)
    {
        Assert.Equal(upper, TextCasing.Convert(text, TextCase.Upper));
        Assert.Equal(lower, TextCasing.Convert(text, TextCase.Lower));
    }

    [Theory]
    [InlineData("INK the *page* first", 5, 3)]   // the middle of a word
    [InlineData("INK the *page* first", 9, 4)]   // inside a word after markup
    [InlineData("INK the *page* first", 20, 5)]  // at the end of the last word
    [InlineData("INK the *page* first", 8, 4)]   // on a marker: the word it introduces
    [InlineData("INK the  page  first", 8, 4)]   // between words: the next word to the right
    public void The_word_under_the_caret_is_found(string text, int caret, int expectedLength)
    {
        var (start, length) = TextCasing.WordAt(text, caret);
        Assert.Equal(expectedLength, length);
        if (length > 0) Assert.Equal(start, TextCasing.WordAt(text, start + length - 1).Start);
    }

    [Fact]
    public void An_empty_line_has_no_word()
    {
        Assert.Equal((0, 0), TextCasing.WordAt("", 0));
    }
}
