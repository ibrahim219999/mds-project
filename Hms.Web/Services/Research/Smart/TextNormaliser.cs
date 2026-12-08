using System.Text.RegularExpressions;

namespace Hms.Web.Services.Research.Smart;

/// <summary>Turns free text into lower-case word tokens with a very light plural stemmer, so "valves" matches "valve".</summary>
public static partial class TextNormaliser
{
    private static readonly HashSet<string> StopWords = new(StringComparer.Ordinal)
    {
        "a", "an", "and", "are", "as", "at", "be", "been", "but", "by", "can", "could", "for", "from", "has", "have",
        "if", "in", "into", "is", "it", "its", "may", "not", "of", "on", "or", "than", "that", "the", "their", "then",
        "there", "these", "this", "to", "was", "were", "when", "which", "while", "will", "with", "would", "all", "any",
        "per", "use", "used", "using", "also", "only", "other", "such", "should"
    };

    [GeneratedRegex(@"[\p{L}\p{N}]+")]
    private static partial Regex WordPattern();

    /// <summary>Lower-case, stemmed word tokens in order of appearance (nothing is removed).</summary>
    public static List<string> Tokenise(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return new List<string>();
        }

        return WordPattern().Matches(text.ToLowerInvariant()).Select(m => Stem(m.Value)).ToList();
    }

    /// <summary>The text as space-separated tokens with a space at each end, so " cardiac pulse " can be found by Contains.</summary>
    public static string ToPaddedText(string? text) => " " + string.Join(' ', Tokenise(text)) + " ";

    /// <summary>The text as space-separated tokens, used to compare phrases such as synonyms.</summary>
    public static string ToPhrase(string? text) => string.Join(' ', Tokenise(text));

    public static bool IsStopWord(string token) => StopWords.Contains(token);

    /// <summary>Removes a plural ending: "devices" gives "device", "batteries" gives "battery"; "glass" and "status" are left alone.</summary>
    public static string Stem(string word)
    {
        if (word.Length <= 3)
        {
            return word;
        }

        if (word.EndsWith("ies", StringComparison.Ordinal) && word.Length > 4)
        {
            return word[..^3] + "y";
        }

        if (word.EndsWith("sses", StringComparison.Ordinal))
        {
            return word[..^2];
        }

        if (word.EndsWith('s') && !word.EndsWith("ss", StringComparison.Ordinal)
            && !word.EndsWith("us", StringComparison.Ordinal) && !word.EndsWith("is", StringComparison.Ordinal))
        {
            return word[..^1];
        }

        return word;
    }
}
