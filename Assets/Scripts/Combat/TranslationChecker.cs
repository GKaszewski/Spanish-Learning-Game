using System;

public static class TranslationChecker
{
    public static bool Check(string input, WordPair word, TranslationDirection direction)
    {
        if (string.IsNullOrEmpty(input)) return false;

        var expected = direction == TranslationDirection.SourceToTarget
            ? word.Target
            : word.Source;

        return string.Equals(input.Trim(), expected, StringComparison.OrdinalIgnoreCase);
    }

    public static string GetDisplayWord(WordPair word, TranslationDirection direction)
    {
        return direction == TranslationDirection.SourceToTarget
            ? word.Source
            : word.Target;
    }

    public static string GetExpectedAnswer(WordPair word, TranslationDirection direction)
    {
        return direction == TranslationDirection.SourceToTarget
            ? word.Target
            : word.Source;
    }

    public static string GetHint(WordPair word, TranslationDirection direction, int hintLength)
    {
        var answer = GetExpectedAnswer(word, direction);
        var len = Math.Min(hintLength, answer.Length);
        return answer.Substring(0, len);
    }
}
