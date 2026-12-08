using Hms.Web.Models.ViewModels.Research;

namespace Hms.Web.Services.Research.Smart;

/// <summary>Search that copes with synonyms and typos, ranks by relevance, and finds related notices (user story US6).</summary>
public interface ISmartSearchService
{
    Task<SearchResult> SearchAsync(SearchCriteria criteria, int pageSize = ISearchService.DefaultPageSize, CancellationToken cancellationToken = default);

    /// <summary>The notices most like the given one: shared distinctive words and the same product code.</summary>
    Task<IReadOnlyList<RelatedNotice>> GetRelatedAsync(int noticeId, int take = 5, CancellationToken cancellationToken = default);
}
