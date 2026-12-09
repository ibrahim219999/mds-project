using Hms.Web.Models;

namespace Hms.Web.Services.Research.Smart;

public sealed class IndexedNotice
{
    public int Id { get; init; }
    public string ProductCode { get; init; } = string.Empty;
    public string FirmName { get; init; } = string.Empty;
    public DateTime? Date { get; init; }
    public IReadOnlyDictionary<NoticeField, string> FieldText { get; init; } = new Dictionary<NoticeField, string>();

    public IReadOnlySet<string> Terms { get; init; } = new HashSet<string>();
}

public sealed class NoticeIndex
{
    private readonly List<string> _vocabulary;

    private NoticeIndex(List<IndexedNotice> notices, Dictionary<string, int> documentFrequency)
    {
        Notices = notices;
        DocumentFrequency = documentFrequency;
        _vocabulary = documentFrequency.Keys.Where(IsCorrectable).ToList();
        ById = notices.ToDictionary(n => n.Id);
    }

    public IReadOnlyList<IndexedNotice> Notices { get; }
    public IReadOnlyDictionary<int, IndexedNotice> ById { get; }

    public IReadOnlyDictionary<string, int> DocumentFrequency { get; }

    public int Count => Notices.Count;

    public static NoticeIndex Build(IEnumerable<Notice> notices)
    {
        var indexed = new List<IndexedNotice>();
        var frequency = new Dictionary<string, int>(StringComparer.Ordinal);

        foreach (var notice in notices)
        {
            var terms = new HashSet<string>(StringComparer.Ordinal);
            terms.UnionWith(TextNormaliser.Tokenise(notice.TradeName));
            terms.UnionWith(TextNormaliser.Tokenise(notice.ProductCodeName));
            terms.UnionWith(TextNormaliser.Tokenise(notice.ProductDescription));
            terms.UnionWith(TextNormaliser.Tokenise(notice.RecallReason));

            var fieldTokens = new HashSet<string>(terms, StringComparer.Ordinal);
            fieldTokens.UnionWith(TextNormaliser.Tokenise(notice.FirmName));
            foreach (var token in fieldTokens)
            {
                frequency[token] = frequency.GetValueOrDefault(token) + 1;
            }

            indexed.Add(new IndexedNotice
            {
                Id = notice.Id,
                ProductCode = notice.ProductCode,
                FirmName = notice.FirmName,
                Date = notice.PostedDate ?? notice.ClassificationDate,
                Terms = terms,
                FieldText = new Dictionary<NoticeField, string>
                {
                    [NoticeField.TradeName] = TextNormaliser.ToPaddedText(notice.TradeName),
                    [NoticeField.ProductCodeName] = TextNormaliser.ToPaddedText(notice.ProductCodeName),
                    [NoticeField.ProductDescription] = TextNormaliser.ToPaddedText(notice.ProductDescription),
                    [NoticeField.RecallReason] = TextNormaliser.ToPaddedText(notice.RecallReason),
                    [NoticeField.FirmName] = TextNormaliser.ToPaddedText(notice.FirmName),
                    [NoticeField.RecallNumber] = TextNormaliser.ToPaddedText(notice.RecallNumber)
                }
            });
        }

        return new NoticeIndex(indexed, frequency);
    }

    public bool ContainsWord(string token) => DocumentFrequency.ContainsKey(token);

    public bool HasWordStartingWith(string prefix) =>
        _vocabulary.Any(w => w.StartsWith(prefix, StringComparison.Ordinal));

    public IReadOnlyList<string> FindCorrections(string token, int maxResults = 3)
    {
        var allowed = TextDistance.AllowedTypos(token.Length);
        if (allowed == 0 || token.Any(char.IsDigit))
        {
            return Array.Empty<string>();
        }

        return _vocabulary
            .Select(word => (Word: word, Distance: TextDistance.Levenshtein(token, word, allowed)))
            .Where(c => c.Distance is > 0 && c.Distance <= allowed)
            .OrderBy(c => c.Distance)
            .ThenByDescending(c => DocumentFrequency[c.Word])
            .ThenBy(c => c.Word, StringComparer.Ordinal)
            .Take(maxResults)
            .Select(c => c.Word)
            .ToList();
    }

    public double Idf(string token) =>
        Math.Log((Count + 1.0) / (DocumentFrequency.GetValueOrDefault(token) + 1.0)) + 1.0;

    private static bool IsCorrectable(string word) => word.Length >= 4 && !word.Any(char.IsDigit);
}
