using Hms.Web.Data;
using Hms.Web.Models;
using Hms.Web.Models.ViewModels.Collab;
using Microsoft.EntityFrameworkCore;

namespace Hms.Web.Services.Collab;

/// <summary>Audit trail implementation. The log has no foreign keys, so names are resolved when it is read.</summary>
public class AuditService : IAuditService
{
    private const int MaxDetailsLength = 1000;

    private readonly AppDbContext _db;
    private readonly TimeProvider _clock;

    public AuditService(AppDbContext db, TimeProvider clock)
    {
        _db = db;
        _clock = clock;
    }

    public void Record(string? userId, string action, int? reviewId, string details)
    {
        _db.AuditLogs.Add(new AuditLog
        {
            UserId = userId,
            Action = action,
            ReviewId = reviewId,
            Details = details.Length > MaxDetailsLength ? details[..MaxDetailsLength] : details,
            Timestamp = _clock.GetUtcNow().UtcDateTime
        });
    }

    public async Task LogAsync(string? userId, string action, int? reviewId, string details)
    {
        Record(userId, action, reviewId, details);
        await _db.SaveChangesAsync();
    }

    public async Task<AuditPageViewModel> GetPageAsync(string employeeId, int? reviewId, int page, int pageSize = 20)
    {
        var ownReviews = _db.RiskReviews.Where(r => r.CreatedById == employeeId);
        var ownIds = ownReviews.Select(r => (int?)r.Id);

        var query = _db.AuditLogs.AsNoTracking()
            .Where(a => a.UserId == employeeId || (a.ReviewId != null && ownIds.Contains(a.ReviewId)));

        if (reviewId.HasValue)
        {
            query = query.Where(a => a.ReviewId == reviewId);
        }

        var total = await query.CountAsync();
        var pageCount = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        page = Math.Clamp(page, 1, pageCount);

        var entries = await query
            .OrderByDescending(a => a.Timestamp).ThenByDescending(a => a.Id)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .ToListAsync();

        var userIds = entries.Where(e => e.UserId != null).Select(e => e.UserId!).Distinct().ToList();
        var names = await _db.Users.Where(u => userIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.DisplayName);

        var reviewIds = entries.Where(e => e.ReviewId != null).Select(e => e.ReviewId!.Value).Distinct().ToList();
        var titles = await _db.RiskReviews.Where(r => reviewIds.Contains(r.Id))
            .ToDictionaryAsync(r => r.Id, r => r.Title);

        var rows = entries.Select(e => new AuditRow(
            e.Timestamp,
            e.UserId != null && names.TryGetValue(e.UserId, out var name) ? name : "Unknown user",
            e.Action,
            e.ReviewId,
            e.ReviewId != null && titles.TryGetValue(e.ReviewId.Value, out var title) ? title : null,
            e.Details)).ToList();

        var options = await ownReviews.OrderBy(r => r.Title)
            .Select(r => new NoticeOption(r.Id, r.Title)).ToListAsync();

        return new AuditPageViewModel
        {
            Entries = rows,
            ReviewOptions = options,
            ReviewId = reviewId,
            Page = page,
            PageCount = pageCount,
            TotalEntries = total
        };
    }
}
