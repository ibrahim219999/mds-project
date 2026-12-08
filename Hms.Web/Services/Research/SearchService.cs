using Hms.Web.Data;
using Hms.Web.Models.ViewModels.Research;
using Microsoft.EntityFrameworkCore;

namespace Hms.Web.Services.Research;

/// <summary>Database-backed keyword search. Every keyword must match (AND); matching is case-insensitive.</summary>
public class SearchService : ISearchService
{
    private readonly AppDbContext _db;

    public SearchService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<SearchResult> SearchAsync(SearchCriteria criteria, int pageSize = ISearchService.DefaultPageSize, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(criteria);
        pageSize = Math.Max(1, pageSize);

        var query = _db.Notices.AsNoTracking()
            .ApplyKeywords(NoticeQueryExtensions.SplitKeywords(criteria.Q))
            .ApplyFilters(criteria)
            .ApplySort(criteria.Sort);

        var total = await query.CountAsync(cancellationToken);
        var page = ClampPage(criteria.Page, total, pageSize);

        var notices = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new SearchResult
        {
            Items = notices.Select(NoticeMapper.ToListItem).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = total,
            IsSmart = false
        };
    }

    public async Task<IReadOnlyList<ProductCodeOption>> GetProductCodesAsync(CancellationToken cancellationToken = default)
    {
        var rows = await _db.Notices.AsNoTracking()
            .Where(n => n.ProductCode != string.Empty)
            .GroupBy(n => n.ProductCode)
            .Select(g => new { Code = g.Key, Name = g.Max(n => n.ProductCodeName) })
            .OrderBy(r => r.Code)
            .ToListAsync(cancellationToken);

        return rows.Select(r => new ProductCodeOption(r.Code, r.Name ?? string.Empty)).ToList();
    }

    /// <summary>Keeps a requested page inside 1..last page, so page 0 or a huge page number still shows something sensible.</summary>
    internal static int ClampPage(int requested, int totalCount, int pageSize)
    {
        var lastPage = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
        return Math.Clamp(requested, 1, lastPage);
    }
}
