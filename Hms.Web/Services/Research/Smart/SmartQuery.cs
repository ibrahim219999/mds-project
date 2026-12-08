namespace Hms.Web.Services.Research.Smart;

/// <summary>How a term in a smart query was matched: as typed, through a synonym, or after fixing a typo.</summary>
public enum MatchKind
{
    Exact,
    Synonym,
    Typo
}

/// <summary>One word or phrase to look for, with the weight (1.0 for exact, lower for guesses) it earns.</summary>
public sealed record TermAlternative(string Phrase, MatchKind Kind, double Factor)
{
    /// <summary>A single exact word also matches longer words that start with it ("trach" finds "tracheostomy").</summary>
    public bool AllowPrefix => Kind == MatchKind.Exact && !Phrase.Contains(' ') && Phrase.Length >= 4;
}

/// <summary>One thing the employee asked for (a word or a known phrase) and every way it can be matched.</summary>
public sealed record QueryTerm(string Source, IReadOnlyList<TermAlternative> Alternatives);

/// <summary>A smart query after analysis: the terms to match and plain-English notes about what was changed.</summary>
public sealed record ParsedQuery(IReadOnlyList<QueryTerm> Terms, IReadOnlyList<string> Notes);
