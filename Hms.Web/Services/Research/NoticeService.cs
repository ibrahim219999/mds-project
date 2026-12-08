using Hms.Web.Data;
using Hms.Web.Models.ViewModels.Research;
using Hms.Web.Services.Research.Smart;
using Microsoft.EntityFrameworkCore;

namespace Hms.Web.Services.Research;

/// <summary>Builds the notice details page: the notice, the employee's reviews that contain it, and related notices.</summary>
public class NoticeService : INoticeService
{
    private readonly AppDbContext _db;
    private readonly ISmartSearchService _smartSearch;

    public NoticeService(AppDbContext db, ISmartSearchService smartSearch)
    {
        _db = db;
        _smartSearch = smartSearch;
    }

    public async Task<NoticeDetailsViewModel?> GetDetailsAsync(int noticeId, string employeeId, CancellationToken cancellationToken = default)
    {
        var notice = await _db.Notices.AsNoTracking().FirstOrDefaultAsync(n => n.Id == noticeId, cancellationToken);
        if (notice == null)
        {
            return null;
        }

        var reviews = await _db.RiskReviews.AsNoTracking()
            .Where(r => r.CreatedById == employeeId)
            .OrderByDescending(r => r.UpdatedAt)
            .Select(r => new
            {
                Option = new ReviewOption(r.Id, r.Title, r.Status),
                Contains = r.ReviewNotices.Any(rn => rn.NoticeId == noticeId)
            })
            .ToListAsync(cancellationToken);

        return new NoticeDetailsViewModel
        {
            Notice = notice,
            InReviews = reviews.Where(r => r.Contains).Select(r => r.Option).ToList(),
            AvailableReviews = reviews.Where(r => !r.Contains).Select(r => r.Option).ToList(),
            Related = await _smartSearch.GetRelatedAsync(noticeId, 5, cancellationToken)
        };
    }
}
