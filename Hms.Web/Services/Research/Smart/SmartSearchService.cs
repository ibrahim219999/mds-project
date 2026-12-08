using Hms.Web.Data;
using Hms.Web.Models.ViewModels.Research;
using Microsoft.EntityFrameworkCore;

namespace Hms.Web.Services.Research.Smart;

/// <summary>
/// Smart search: each query term may match as typed, through a synonym, or after a typo fix. A notice must
/// match every term (or, if none does, some terms). Matches are scored by field weight and ranked, and each
/// result carries a "matched" explanation. The index is cached, so only the first search pays to build it.
/// </summary>
public class SmartSearchService : ISmartSearchService
{
    private const double SameProductCodeBonus = 3.0;
    private const double SameFirmBonus = 1.0;
    private const double MaxCommonTermShare = 0.3;
    private const int SharedTermsShown = 5;

    private readonly AppDbContext _db;
    private readonly ISearchService _keywordSearch;
    private readonly NoticeIndexCache _indexCache;
    private readonly SmartQueryParser _parser;

    public SmartSearchService(AppDbContext db, ISearchService keywordSearch, NoticeIndexCache indexCache, SynonymDictionary synonyms)
    {
        _db = db;
        _keywordSearch = keywordSearch;
        _indexCache = indexCache;
        _parser = new SmartQueryParser(synonyms);
    }

    public async Task<SearchResult> SearchAsync(SearchCriteria criteria, int pageSize = ISearchService.DefaultPageSize, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(criteria);
        pageSize = Math.Max(1, pageSize);

        var index = await _indexCache.GetAsync(_db, cancellationToken);
        var parsed = _parser.Parse(criteria.Q, index);
        if (parsed.Terms.Count == 0)
        {
            var plain = await _keywordSearch.SearchAsync(criteria.WithKeywords(null), pageSize, cancellationToken);
            return new SearchResult
            {
                Items = plain.Items,
                Page = plain.Page,
                PageSize = plain.PageSize,
                TotalCount = plain.TotalCount,
                IsSmart = true
            };
        }

        var allowedIds = (await _db.Notices.AsNoTracking()
            .ApplyFilters(criteria)
            .Select(n => n.Id)
            .ToListAsync(cancellationToken)).ToHashSet();

        var evaluations = index.Notices
            .Where(n => allowedIds.Contains(n.Id))
            .Select(n => (Notice: n, Match: Evaluate(n, parsed.Terms, explain: false)))
            .ToList();

        var hits = evaluations.Where(e => e.Match.MatchedAllTerms).ToList();
        var relaxed = false;
        if (hits.Count == 0 && parsed.Terms.Count > 1)
        {
            hits = evaluations.Where(e => e.Match.Score > 0).ToList();
            relaxed = hits.Count > 0;
        }

        var page = SearchService.ClampPage(criteria.Page, hits.Count, pageSize);
        var items = criteria.Sort == SearchSort.Relevance
            ? await PageByRelevanceAsync(hits.Select(h => (h.Notice, h.Match.Score)).ToList(), page, pageSize, cancellationToken)
            : await PageBySortAsync(hits.Select(h => h.Notice.Id).ToList(), criteria.Sort, page, pageSize, cancellationToken);

        var byId = hits.ToDictionary(h => h.Notice.Id, h => h.Notice);
        foreach (var item in items)
        {
            var match = Evaluate(byId[item.Id], parsed.Terms, explain: true);
            item.Score = Math.Round(match.Score, 1);
            item.Matches = match.Explanation;
        }

        return new SearchResult
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = hits.Count,
            IsSmart = true,
            IsRelaxed = relaxed,
            Notes = parsed.Notes
        };
    }

    public async Task<IReadOnlyList<RelatedNotice>> GetRelatedAsync(int noticeId, int take = 5, CancellationToken cancellationToken = default)
    {
        var index = await _indexCache.GetAsync(_db, cancellationToken);
        if (!index.ById.TryGetValue(noticeId, out var target))
        {
            return Array.Empty<RelatedNotice>();
        }

        var distinctive = target.Terms
            .Where(t => t.Length >= 3 && !t.Any(char.IsDigit) && !TextNormaliser.IsStopWord(t)
                && index.DocumentFrequency[t] <= MaxCommonTermShare * index.Count)
            .ToHashSet(StringComparer.Ordinal);

        var scored = new List<(IndexedNotice Notice, double Score, bool SameCode, List<string> Shared)>();
        foreach (var other in index.Notices.Where(n => n.Id != noticeId))
        {
            var shared = distinctive.Where(other.Terms.Contains).OrderByDescending(index.Idf).ToList();
            var sameCode = target.ProductCode.Length > 0 && target.ProductCode == other.ProductCode;
            if (shared.Count == 0 && !sameCode)
            {
                continue;
            }

            var score = shared.Sum(index.Idf)
                + (sameCode ? SameProductCodeBonus : 0)
                + (target.FirmName.Length > 0 && target.FirmName == other.FirmName ? SameFirmBonus : 0);
            scored.Add((other, score, sameCode, shared));
        }

        var top = scored
            .OrderByDescending(s => s.Score)
            .ThenByDescending(s => s.Notice.Date)
            .ThenBy(s => s.Notice.Id)
            .Take(take)
            .ToList();

        var ids = top.Select(t => t.Notice.Id).ToList();
        var notices = await _db.Notices.AsNoTracking()
            .Where(n => ids.Contains(n.Id))
            .ToDictionaryAsync(n => n.Id, cancellationToken);

        return top
            .Where(t => notices.ContainsKey(t.Notice.Id))
            .Select(t => new RelatedNotice
            {
                Item = NoticeMapper.ToListItem(notices[t.Notice.Id]),
                Score = Math.Round(t.Score, 1),
                SameProductCode = t.SameCode,
                SharedTerms = t.Shared.Take(SharedTermsShown).ToList()
            })
            .ToList();
    }

    /// <summary>Scores one notice against every term. Each term earns the weight of each field it matches in, scaled by match quality.</summary>
    internal static NoticeMatch Evaluate(IndexedNotice notice, IReadOnlyList<QueryTerm> terms, bool explain)
    {
        var total = 0.0;
        var matchedTerms = 0;
        var explanation = new List<string>();

        foreach (var term in terms)
        {
            var termScore = 0.0;
            foreach (var field in NoticeFieldInfo.All)
            {
                var text = notice.FieldText[field];
                var best = 0.0;
                foreach (var alternative in term.Alternatives)
                {
                    if (best < alternative.Factor && FieldContains(text, alternative))
                    {
                        best = alternative.Factor;
                    }
                }

                termScore += best * NoticeFieldInfo.Weight(field);
            }

            if (termScore > 0)
            {
                matchedTerms++;
                total += termScore;
                if (explain)
                {
                    explanation.AddRange(Explain(notice, term));
                }
            }
        }

        return new NoticeMatch(total, matchedTerms == terms.Count, explanation);
    }

    private static bool FieldContains(string paddedText, TermAlternative alternative) =>
        alternative.AllowPrefix
            ? paddedText.Contains(" " + alternative.Phrase, StringComparison.Ordinal)
            : paddedText.Contains(" " + alternative.Phrase + " ", StringComparison.Ordinal);

    /// <summary>One line per alternative that matched, naming the fields it was found in.</summary>
    private static IEnumerable<string> Explain(IndexedNotice notice, QueryTerm term)
    {
        foreach (var alternative in term.Alternatives)
        {
            var fields = NoticeFieldInfo.All
                .Where(f => FieldContains(notice.FieldText[f], alternative))
                .Select(NoticeFieldInfo.Label)
                .ToList();
            if (fields.Count == 0)
            {
                continue;
            }

            var where = string.Join(", ", fields);
            yield return alternative.Kind switch
            {
                MatchKind.Synonym => $"\"{term.Source}\" matched synonym \"{alternative.Phrase}\" in {where}",
                MatchKind.Typo => $"\"{term.Source}\" matched \"{alternative.Phrase}\" (typo fixed) in {where}",
                _ => $"\"{term.Source}\" in {where}"
            };
        }
    }

    private async Task<List<NoticeListItem>> PageByRelevanceAsync(
        List<(IndexedNotice Notice, double Score)> hits, int page, int pageSize, CancellationToken cancellationToken)
    {
        var ids = hits
            .OrderByDescending(h => h.Score)
            .ThenByDescending(h => h.Notice.Date)
            .ThenBy(h => h.Notice.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(h => h.Notice.Id)
            .ToList();

        var notices = await _db.Notices.AsNoTracking()
            .Where(n => ids.Contains(n.Id))
            .ToDictionaryAsync(n => n.Id, cancellationToken);

        return ids.Where(notices.ContainsKey).Select(id => NoticeMapper.ToListItem(notices[id])).ToList();
    }

    private async Task<List<NoticeListItem>> PageBySortAsync(
        List<int> matchedIds, SearchSort sort, int page, int pageSize, CancellationToken cancellationToken)
    {
        var notices = await _db.Notices.AsNoTracking()
            .Where(n => matchedIds.Contains(n.Id))
            .ApplySort(sort)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return notices.Select(NoticeMapper.ToListItem).ToList();
    }

    /// <summary>The outcome of scoring one notice.</summary>
    internal sealed record NoticeMatch(double Score, bool MatchedAllTerms, IReadOnlyList<string> Explanation);
}
