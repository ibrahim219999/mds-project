using Hms.Web.Models.ViewModels.Research;

namespace Hms.Web.Services.Research;

/// <summary>Keyword search over the recall notices with filters, sorting and paging (user stories US1 and US2).</summary>
public interface ISearchService
{
    public const int DefaultPageSize = 20;

    Task<SearchResult> SearchAsync(SearchCriteria criteria, int pageSize = DefaultPageSize, CancellationToken cancellationToken = default);

    /// <summary>Distinct product codes (with names) for the filter drop-down.</summary>
    Task<IReadOnlyList<ProductCodeOption>> GetProductCodesAsync(CancellationToken cancellationToken = default);
}
