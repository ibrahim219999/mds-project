using Hms.Web.Models.ViewModels.Research;

namespace Hms.Web.Services.Research.Smart;

public interface ISmartSearchService
{
    Task<SearchResult> SearchAsync(SearchCriteria criteria, int pageSize = ISearchService.DefaultPageSize, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RelatedNotice>> GetRelatedAsync(int noticeId, int take = 5, CancellationToken cancellationToken = default);
}
