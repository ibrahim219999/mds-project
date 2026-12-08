using Hms.Web.Auth;
using Hms.Web.Data;
using Hms.Web.Models;
using Hms.Web.Models.ViewModels.Collab;
using Microsoft.EntityFrameworkCore;

namespace Hms.Web.Services.Collab;

/// <summary>
/// Comment rules: text is trimmed and must be 1-2000 characters, a notice must belong to the review, and the
/// author role is decided here (never taken from the request).
/// </summary>
public class CommentService : ICommentService
{
    private readonly AppDbContext _db;
    private readonly IAccessPolicy _access;
    private readonly IAuditService _audit;
    private readonly TimeProvider _clock;
    private readonly ILogger<CommentService> _logger;

    public CommentService(AppDbContext db, IAccessPolicy access, IAuditService audit, TimeProvider clock, ILogger<CommentService> logger)
    {
        _db = db;
        _access = access;
        _audit = audit;
        _clock = clock;
        _logger = logger;
    }

    public async Task<CommentResult> AddCustomerCommentAsync(int reviewId, string customerId, int? noticeId, string? text)
    {
        if (!await _access.CanCustomerViewAsync(reviewId, customerId))
        {
            return new CommentResult(CommentOutcome.NotFound);
        }

        return await AddAsync(reviewId, customerId, Roles.Customer, noticeId, text, AuditActions.CommentAdded, isRead: false);
    }

    public async Task<CommentResult> AddEmployeeReplyAsync(int reviewId, string employeeId, int? noticeId, string? text)
    {
        if (!await _access.IsReviewOwnerAsync(reviewId, employeeId))
        {
            return new CommentResult(CommentOutcome.NotFound);
        }

        return await AddAsync(reviewId, employeeId, Roles.Employee, noticeId, text, AuditActions.ReplyAdded, isRead: true);
    }

    public async Task<int> CountUnreadAsync(string employeeId) =>
        await _db.Comments.CountAsync(c =>
            !c.IsRead && c.AuthorRole == Roles.Customer && c.Review!.CreatedById == employeeId);

    public async Task<int?> MarkReadAsync(int reviewId, string employeeId, int? commentId)
    {
        if (!await _access.IsReviewOwnerAsync(reviewId, employeeId))
        {
            return null;
        }

        var unread = _db.Comments.Where(c => c.ReviewId == reviewId && !c.IsRead);
        if (commentId.HasValue)
        {
            unread = unread.Where(c => c.Id == commentId.Value);
        }

        return await unread.ExecuteUpdateAsync(setters => setters.SetProperty(c => c.IsRead, true));
    }

    // Shared by customers and employees once access has been checked.
    private async Task<CommentResult> AddAsync(int reviewId, string authorId, string role, int? noticeId, string? text, string action, bool isRead)
    {
        var trimmed = (text ?? string.Empty).Trim();
        if (trimmed.Length == 0)
        {
            return new CommentResult(CommentOutcome.Invalid, "Write a comment first.");
        }

        if (trimmed.Length > CommentRules.MaxLength)
        {
            return new CommentResult(CommentOutcome.Invalid, $"A comment can be at most {CommentRules.MaxLength} characters.");
        }

        if (noticeId.HasValue && !await _db.ReviewNotices.AnyAsync(rn => rn.ReviewId == reviewId && rn.NoticeId == noticeId))
        {
            return new CommentResult(CommentOutcome.Invalid, "That notice is not part of this review.");
        }

        var comment = new Comment
        {
            ReviewId = reviewId,
            NoticeId = noticeId,
            AuthorId = authorId,
            AuthorRole = role,
            Text = trimmed,
            CreatedAt = _clock.GetUtcNow().UtcDateTime,
            IsRead = isRead
        };

        try
        {
            _db.Comments.Add(comment);
            var target = noticeId.HasValue ? $"notice {noticeId}" : "the review";
            _audit.Record(authorId, action, reviewId, $"{role} comment on {target} ({trimmed.Length} characters)");
            await _db.SaveChangesAsync();
            return new CommentResult(CommentOutcome.Added, Comment: comment);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Could not save a comment on review {ReviewId}", reviewId);
            _db.ChangeTracker.Clear();
            return new CommentResult(CommentOutcome.Failed, "Your comment could not be saved. Please try again.");
        }
    }
}
