using Hms.Web.Auth;
using Hms.Web.Data;
using Hms.Web.Models.ViewModels.Collab;
using Microsoft.EntityFrameworkCore;

namespace Hms.Web.Services.Collab;

/// <summary>
/// Builds the customer portal pages. A customer sees the employee's comments and their own comments, never
/// another customer's comments on the same review.
/// </summary>
public class PortalService : IPortalService
{
    private readonly AppDbContext _db;
    private readonly IAccessPolicy _access;
    private readonly IAuditService _audit;

    public PortalService(AppDbContext db, IAccessPolicy access, IAuditService audit)
    {
        _db = db;
        _access = access;
        _audit = audit;
    }

    public async Task<IReadOnlyList<PortalIndexItem>> ListAsync(string customerId)
    {
        var shares = await _db.Shares.AsNoTracking()
            .Include(s => s.Review).Include(s => s.SharedBy)
            .Where(s => s.CustomerId == customerId && s.RevokedAt == null)
            .OrderByDescending(s => s.SharedAt).ThenByDescending(s => s.Id)
            .ToListAsync();

        var reviewIds = shares.Select(s => s.ReviewId).Distinct().ToList();
        var commentCounts = await _db.Comments
            .Where(c => reviewIds.Contains(c.ReviewId) && (c.AuthorId == customerId || c.AuthorRole == Roles.Employee))
            .GroupBy(c => c.ReviewId)
            .Select(g => new { ReviewId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.ReviewId, x => x.Count);

        return shares
            .DistinctBy(s => s.ReviewId)
            .Select(s => new PortalIndexItem(
                s.ReviewId,
                s.Review?.Title ?? string.Empty,
                s.Review?.DeviceUnderReview ?? string.Empty,
                s.SharedAt,
                s.SharedBy?.DisplayName ?? "ANDtr",
                commentCounts.GetValueOrDefault(s.ReviewId)))
            .ToList();
    }

    public async Task<PortalReviewViewModel?> GetReviewAsync(int reviewId, string customerId)
    {
        if (!await _access.CanCustomerViewAsync(reviewId, customerId))
        {
            return null;
        }

        var review = await _db.RiskReviews.AsNoTracking().FirstOrDefaultAsync(r => r.Id == reviewId);
        var share = await _db.Shares.AsNoTracking().Include(s => s.SharedBy)
            .Where(s => s.ReviewId == reviewId && s.CustomerId == customerId && s.RevokedAt == null)
            .OrderByDescending(s => s.SharedAt)
            .FirstOrDefaultAsync();
        if (review == null || share == null)
        {
            return null;
        }

        var reviewNotices = await _db.ReviewNotices.AsNoTracking().Include(rn => rn.Notice)
            .Where(rn => rn.ReviewId == reviewId && rn.Notice != null)
            .OrderByDescending(rn => rn.Relevance).ThenBy(rn => rn.Notice!.RecallNumber)
            .ToListAsync();

        var notices = reviewNotices.Select(rn =>
        {
            var n = rn.Notice!;
            return new PortalNoticeItem(
                n.Id, n.RecallNumber, n.TradeName, n.ProductDescription, n.ProductCode, n.ProductCodeName,
                n.FirmName, n.RecallClass, n.PostedDate, n.ClassificationDate, n.TerminationDate,
                n.RecallReason, rn.Relevance, rn.EmployeeComment);
        }).ToList();

        var labels = reviewNotices.ToDictionary(rn => rn.NoticeId, rn => CommentMapper.NoticeLabel(rn.Notice!));

        var comments = await _db.Comments.AsNoTracking().Include(c => c.Author)
            .Where(c => c.ReviewId == reviewId && (c.AuthorId == customerId || c.AuthorRole == Roles.Employee))
            .ToListAsync();

        await _audit.LogAsync(customerId, AuditActions.ReviewViewed, reviewId, "Customer opened the shared review");

        return new PortalReviewViewModel
        {
            ReviewId = review.Id,
            Title = review.Title,
            Description = review.Description,
            Device = review.DeviceUnderReview,
            Findings = review.Findings,
            SharedByName = share.SharedBy?.DisplayName ?? "ANDtr",
            SharedAt = share.SharedAt,
            Notices = notices,
            Comments = CommentMapper.ToItems(comments, customerId, labels),
            NoticeOptions = labels.Select(l => new NoticeOption(l.Key, l.Value)).OrderBy(o => o.Label).ToList()
        };
    }
}
