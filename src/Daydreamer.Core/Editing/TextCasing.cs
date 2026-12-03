using System.Globalization;

namespace Daydreamer.Core.Editing;

/// <summary>Which way to change the case of some text.</summary>
public enum TextCase { Upper, Lower }

/// <summary>
/// The UPPERCASE and lowercase commands (Ctrl+Shift+U and Ctrl+Alt+U): they rewrite the selected text,
/// or the word under the caret when nothing is selected, and leave everything around it alone.
/// </summary>
public static class TextCasing
{
    public static string Convert(string text, TextCase to) => to == TextCase.Upper
        ? text.ToUpper(CultureInfo.CurrentCulture)
        : text.ToLower(CultureInfo.CurrentCulture);

    /// <summary>
    /// The word the caret sits in — letters, digits and apostrophes — or, when the caret is between
    /// words, the next word to the right. Returns where it starts and how long it is.
    /// </summary>
    public static (int Start, int Length) WordAt(string text, int caret)
    {
        if (text.Length == 0) return (0, 0);

        int at = Math.Clamp(caret, 0, text.Length);
        int start = at, end = at;
        while (start > 0 && IsWordChar(text[start - 1])) start--;
        while (end < text.Length && IsWordChar(text[end])) end++;

        if (start == end)
        {
            while (end < text.Length && !IsWordChar(text[end])) end++;
            start = end;
            while (end < text.Length && IsWordChar(text[end])) end++;
        }
        return (start, end - start);
    }

    private static bool IsWordChar(char c) => char.IsLetterOrDigit(c) || c is '\'' or '’';
}
