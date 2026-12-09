using Hms.Web.Models.ViewModels.Research;

namespace Hms.Web.Services.Research;

public interface ISearchService
{
    public const int DefaultPageSize = 20;

    Task<SearchResult> SearchAsync(SearchCriteria criteria, int pageSize = DefaultPageSize, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProductCodeOption>> GetProductCodesAsync(CancellationToken cancellationToken = default);
}
