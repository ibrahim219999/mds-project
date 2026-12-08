using Hms.Web.Auth;
using Hms.Web.Data;
using Hms.Web.Models.ViewModels.Collab;
using Microsoft.EntityFrameworkCore;

namespace Hms.Web.Services.Collab;

/// <summary>Builds the employee-side feedback pages. Only reviews the employee created are ever returned.</summary>
public class FeedbackService : IFeedbackService
{
    private readonly AppDbContext _db;

    public FeedbackService(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<FeedbackIndexItem>> GetOverviewAsync(string employeeId)
    {
        var reviews = await _db.RiskReviews.AsNoTracking()
            .Where(r => r.CreatedById == employeeId)
            .Select(r => new
            {
                r.Id,
                r.Title,
                r.Status,
                ActiveShares = r.Shares.Count(s => s.RevokedAt == null),
                CommentCount = r.Comments.Count,
                Unread = r.Comments.Count(c => !c.IsRead && c.AuthorRole == Roles.Customer),
                LastActivity = r.Comments.Max(c => (DateTime?)c.CreatedAt)
            })
            .ToListAsync();

        return reviews
            .Where(r => r.ActiveShares > 0 || r.CommentCount > 0)
            .OrderByDescending(r => r.Unread).ThenByDescending(r => r.LastActivity)
            .Select(r => new FeedbackIndexItem(r.Id, r.Title, r.Status.ToString(), r.ActiveShares, r.CommentCount, r.Unread, r.LastActivity))
            .ToList();
    }

    public async Task<FeedbackReviewViewModel?> GetReviewAsync(int reviewId, string employeeId)
    {
        var review = await _db.RiskReviews.AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == reviewId && r.CreatedById == employeeId);
        if (review == null)
        {
            return null;
        }

        var reviewNotices = await _db.ReviewNotices.AsNoTracking().Include(rn => rn.Notice)
            .Where(rn => rn.ReviewId == reviewId && rn.Notice != null)
            .ToListAsync();
        var labels = reviewNotices.ToDictionary(rn => rn.NoticeId, rn => CommentMapper.NoticeLabel(rn.Notice!));

        var comments = await _db.Comments.AsNoTracking().Include(c => c.Author)
            .Where(c => c.ReviewId == reviewId)
            .ToListAsync();

        var sharedWith = await _db.Shares.AsNoTracking().Include(s => s.Customer)
            .Where(s => s.ReviewId == reviewId && s.RevokedAt == null)
            .Select(s => s.Customer!.DisplayName + " (" + s.Customer.Organisation + ")")
            .Distinct()
            .ToListAsync();

        return new FeedbackReviewViewModel
        {
            ReviewId = review.Id,
            Title = review.Title,
            Status = review.Status.ToString(),
            UnreadCount = comments.Count(c => !c.IsRead && c.AuthorRole == Roles.Customer),
            SharedWith = sharedWith,
            Comments = CommentMapper.ToItems(comments, employeeId, labels),
            NoticeOptions = labels.Select(l => new NoticeOption(l.Key, l.Value)).OrderBy(o => o.Label).ToList()
        };
    }
}
