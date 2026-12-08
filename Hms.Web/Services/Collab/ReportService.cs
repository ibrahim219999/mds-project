using Hms.Web.Data;
using Hms.Web.Models.Enums;
using Hms.Web.Models.ViewModels.Collab;
using Microsoft.EntityFrameworkCore;

namespace Hms.Web.Services.Collab;

/// <summary>Collects the data of one review for the report: totals per relevance, notices and who it was shared with.</summary>
public class ReportService : IReportService
{
    private readonly AppDbContext _db;
    private readonly IReportPdfRenderer _renderer;
    private readonly IAuditService _audit;
    private readonly TimeProvider _clock;

    public ReportService(AppDbContext db, IReportPdfRenderer renderer, IAuditService audit, TimeProvider clock)
    {
        _db = db;
        _renderer = renderer;
        _audit = audit;
        _clock = clock;
    }

    public async Task<ReportViewModel?> BuildAsync(int reviewId, string employeeId)
    {
        var review = await _db.RiskReviews.AsNoTracking().Include(r => r.CreatedBy)
            .FirstOrDefaultAsync(r => r.Id == reviewId && r.CreatedById == employeeId);
        if (review == null)
        {
            return null;
        }

        var reviewNotices = await _db.ReviewNotices.AsNoTracking().Include(rn => rn.Notice)
            .Where(rn => rn.ReviewId == reviewId && rn.Notice != null)
            .ToListAsync();

        var rows = reviewNotices
            .OrderByDescending(rn => rn.Relevance).ThenBy(rn => rn.Notice!.RecallNumber)
            .Select(rn => new ReportNoticeRow(
                rn.Notice!.RecallNumber, rn.Notice.TradeName, rn.Notice.FirmName, rn.Notice.RecallClass,
                rn.Notice.PostedDate, rn.Notice.RecallReason, rn.Relevance, rn.EmployeeComment))
            .ToList();

        var sharedWith = await _db.Shares.AsNoTracking().Include(s => s.Customer)
            .Where(s => s.ReviewId == reviewId && s.RevokedAt == null)
            .Select(s => s.Customer!.DisplayName + " (" + s.Customer.Organisation + ")")
            .Distinct()
            .ToListAsync();

        return new ReportViewModel
        {
            ReviewId = review.Id,
            Title = review.Title,
            Description = review.Description,
            Device = review.DeviceUnderReview,
            Findings = review.Findings,
            Status = review.Status.ToString(),
            PreparedBy = review.CreatedBy?.DisplayName ?? string.Empty,
            GeneratedAt = _clock.GetUtcNow().UtcDateTime,
            TotalNotices = rows.Count,
            HighCount = rows.Count(r => r.Relevance == RelevanceRating.High),
            MediumCount = rows.Count(r => r.Relevance == RelevanceRating.Medium),
            LowCount = rows.Count(r => r.Relevance == RelevanceRating.Low),
            NotRatedCount = rows.Count(r => r.Relevance == RelevanceRating.NotRated),
            SharedWith = sharedWith,
            Notices = rows
        };
    }

    public async Task<ReportPdf?> GeneratePdfAsync(int reviewId, string employeeId)
    {
        var report = await BuildAsync(reviewId, employeeId);
        if (report == null)
        {
            return null;
        }

        var content = _renderer.Render(report);
        await _audit.LogAsync(employeeId, AuditActions.ReportGenerated, reviewId, "PDF report generated");
        return new ReportPdf($"risk-review-{reviewId}.pdf", content);
    }
}
