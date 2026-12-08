namespace Hms.Web.Services.Research.Smart;

/// <summary>Turns the typed query into terms: groups known phrases, fixes typos against the data, and adds synonyms.</summary>
public sealed class SmartQueryParser
{
    public const int MaxTerms = 10;
    private const double SynonymFactor = 0.7;
    private const double TypoFactor = 0.8;

    private readonly SynonymDictionary _synonyms;

    public SmartQueryParser(SynonymDictionary synonyms)
    {
        _synonyms = synonyms;
    }

    public ParsedQuery Parse(string? query, NoticeIndex index)
    {
        var tokens = TextNormaliser.Tokenise(query);
        var terms = new List<QueryTerm>();
        var notes = new List<string>();
        var seen = new HashSet<string>(StringComparer.Ordinal);

        var i = 0;
        while (i < tokens.Count && terms.Count < MaxTerms)
        {
            var phrase = MatchPhrase(tokens, i);
            var source = phrase ?? tokens[i];
            i += phrase == null ? 1 : phrase.Split(' ').Length;

            var worthSearching = phrase != null || _synonyms.Contains(source)
                || (source.Length >= 2 && !TextNormaliser.IsStopWord(source));
            if (worthSearching && seen.Add(source))
            {
                terms.Add(BuildTerm(source, index, notes));
            }
        }

        return new ParsedQuery(terms, notes);
    }

    /// <summary>Looks for the longest known multi-word phrase starting at the given position.</summary>
    private string? MatchPhrase(List<string> tokens, int start)
    {
        for (var length = Math.Min(_synonyms.MaxPhraseWords, tokens.Count - start); length >= 2; length--)
        {
            var candidate = string.Join(' ', tokens.Skip(start).Take(length));
            if (_synonyms.Contains(candidate))
            {
                return candidate;
            }
        }

        return null;
    }

    private QueryTerm BuildTerm(string source, NoticeIndex index, List<string> notes)
    {
        var alternatives = new List<TermAlternative>();
        var bases = new List<string> { source };
        var isSingleWord = !source.Contains(' ');

        var knownWord = !isSingleWord || _synonyms.Contains(source) || index.ContainsWord(source) || index.HasWordStartingWith(source);
        if (knownWord)
        {
            alternatives.Add(new TermAlternative(source, MatchKind.Exact, 1.0));
        }
        else
        {
            var corrections = index.FindCorrections(source);
            if (corrections.Count == 0)
            {
                alternatives.Add(new TermAlternative(source, MatchKind.Exact, 1.0));
            }

            foreach (var correction in corrections)
            {
                alternatives.Add(new TermAlternative(correction, MatchKind.Typo, TypoFactor));
                bases.Add(correction);
            }

            if (corrections.Count > 0)
            {
                notes.Add($"No notice uses \"{source}\"; also searched for {string.Join(", ", corrections.Select(c => "\"" + c + "\""))}.");
            }
        }

        var synonymPhrases = bases
            .SelectMany(b => _synonyms.GetSynonyms(b))
            .Where(s => alternatives.All(a => a.Phrase != s))
            .Distinct()
            .ToList();
        foreach (var synonym in synonymPhrases)
        {
            alternatives.Add(new TermAlternative(synonym, MatchKind.Synonym, SynonymFactor));
        }

        if (synonymPhrases.Count > 0)
        {
            notes.Add($"\"{source}\" also searched as: {string.Join(", ", synonymPhrases)}.");
        }

        return new QueryTerm(source, alternatives);
    }
}
