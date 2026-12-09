namespace Hms.Web.Services.Research.Smart;

public enum MatchKind
{
    Exact,
    Synonym,
    Typo
}

public sealed record TermAlternative(string Phrase, MatchKind Kind, double Factor)
{
    public bool AllowPrefix => Kind == MatchKind.Exact && !Phrase.Contains(' ') && Phrase.Length >= 4;
}

public sealed record QueryTerm(string Source, IReadOnlyList<TermAlternative> Alternatives);

public sealed record ParsedQuery(IReadOnlyList<QueryTerm> Terms, IReadOnlyList<string> Notes);
