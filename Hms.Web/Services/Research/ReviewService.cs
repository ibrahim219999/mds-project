using Hms.Web.Data;
using Hms.Web.Models;
using Hms.Web.Models.Enums;
using Hms.Web.Models.ViewModels.Research;
using Microsoft.EntityFrameworkCore;

namespace Hms.Web.Services.Research;

/// <summary>Implements the risk review rules on top of the database. See <see cref="IReviewService"/>.</summary>
public class ReviewService : IReviewService
{
    public const int MaxTitleLength = 200;
    public const int MaxDeviceLength = 200;
    public const int MaxDescriptionLength = 4000;
    public const int MaxFindingsLength = 8000;
    public const int MaxCommentLength = 4000;
    public const int MaxNoticesPerAdd = 100;

    private readonly AppDbContext _db;
    private readonly ILogger<ReviewService> _logger;

    public ReviewService(AppDbContext db, ILogger<ReviewService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<IReadOnlyList<ReviewListItem>> ListAsync(string ownerId, CancellationToken cancellationToken = default)
    {
        return await _db.RiskReviews.AsNoTracking()
            .Where(r => r.CreatedById == ownerId)
            .OrderByDescending(r => r.UpdatedAt)
            .Select(r => new ReviewListItem
            {
                Id = r.Id,
                Title = r.Title,
                DeviceUnderReview = r.DeviceUnderReview,
                Status = r.Status,
                UpdatedAt = r.UpdatedAt,
                NoticeCount = r.ReviewNotices.Count,
                HighCount = r.ReviewNotices.Count(rn => rn.Relevance == RelevanceRating.High)
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<ReviewDetailsViewModel?> GetDetailsAsync(int reviewId, string ownerId, CancellationToken cancellationToken = default)
    {
        var review = await _db.RiskReviews.AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == reviewId && r.CreatedById == ownerId, cancellationToken);
        if (review == null)
        {
            return null;
        }

        var notices = await _db.ReviewNotices.AsNoTracking()
            .Where(rn => rn.ReviewId == reviewId)
            .OrderByDescending(rn => rn.Relevance)
            .ThenBy(rn => rn.AddedAt)
            .Select(rn => new ReviewNoticeItem
            {
                NoticeId = rn.NoticeId,
                RecallNumber = rn.Notice!.RecallNumber,
                TradeName = rn.Notice.TradeName,
                ProductCodeName = rn.Notice.ProductCodeName,
                FirmName = rn.Notice.FirmName,
                RecallClass = rn.Notice.RecallClass,
                Relevance = rn.Relevance,
                EmployeeComment = rn.EmployeeComment,
                AddedAt = rn.AddedAt
            })
            .ToListAsync(cancellationToken);

        return new ReviewDetailsViewModel
        {
            Id = review.Id,
            Title = review.Title,
            Description = review.Description,
            DeviceUnderReview = review.DeviceUnderReview,
            Findings = review.Findings,
            Status = review.Status,
            CreatedAt = review.CreatedAt,
            UpdatedAt = review.UpdatedAt,
            Notices = notices,
            Summary = Summarise(notices.Select(n => n.Relevance))
        };
    }

    public async Task<ReviewInput?> GetInputAsync(int reviewId, string ownerId, CancellationToken cancellationToken = default)
    {
        return await _db.RiskReviews.AsNoTracking()
            .Where(r => r.Id == reviewId && r.CreatedById == ownerId)
            .Select(r => new ReviewInput { Title = r.Title, DeviceUnderReview = r.DeviceUnderReview, Description = r.Description })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<OperationResult> CreateAsync(string ownerId, ReviewInput input, CancellationToken cancellationToken = default)
    {
        var problem = Validate(input);
        if (problem != null)
        {
            return OperationResult.Invalid(problem);
        }

        var now = DateTime.UtcNow;
        var review = new RiskReview
        {
            Title = input.Title.Trim(),
            DeviceUnderReview = (input.DeviceUnderReview ?? string.Empty).Trim(),
            Description = (input.Description ?? string.Empty).Trim(),
            Status = ReviewStatus.Draft,
            CreatedById = ownerId,
            CreatedAt = now,
            UpdatedAt = now
        };

        _db.RiskReviews.Add(review);
        return await TrySaveAsync(cancellationToken)
            ? OperationResult.Success("Review created.", review.Id)
            : OperationResult.Failed("The review could not be created. Please try again.");
    }

    public async Task<OperationResult> UpdateAsync(int reviewId, string ownerId, ReviewInput input, CancellationToken cancellationToken = default)
    {
        var problem = Validate(input);
        if (problem != null)
        {
            return OperationResult.Invalid(problem);
        }

        var review = await FindOwnedAsync(reviewId, ownerId, cancellationToken);
        if (review == null)
        {
            return OperationResult.NotFound();
        }

        review.Title = input.Title.Trim();
        review.DeviceUnderReview = (input.DeviceUnderReview ?? string.Empty).Trim();
        review.Description = (input.Description ?? string.Empty).Trim();
        review.UpdatedAt = DateTime.UtcNow;
        return await SaveAsync("The review could not be saved. Please try again.", "Review updated.", reviewId, cancellationToken);
    }

    public async Task<OperationResult> DeleteAsync(int reviewId, string ownerId, CancellationToken cancellationToken = default)
    {
        var review = await FindOwnedAsync(reviewId, ownerId, cancellationToken);
        if (review == null)
        {
            return OperationResult.NotFound();
        }

        _db.RiskReviews.Remove(review);
        return await SaveAsync("The review could not be deleted. Please try again.", "Review deleted.", null, cancellationToken);
    }

    public async Task<OperationResult> AddNoticesAsync(int reviewId, string ownerId, IEnumerable<int> noticeIds, CancellationToken cancellationToken = default)
    {
        var review = await FindOwnedAsync(reviewId, ownerId, cancellationToken);
        if (review == null)
        {
            return OperationResult.NotFound();
        }

        var requested = noticeIds.Where(id => id > 0).Distinct().ToList();
        if (requested.Count == 0)
        {
            return OperationResult.Invalid("Please select at least one notice.");
        }

        if (requested.Count > MaxNoticesPerAdd)
        {
            return OperationResult.Invalid($"You can add at most {MaxNoticesPerAdd} notices at a time.");
        }

        var alreadyIn = await _db.ReviewNotices
            .Where(rn => rn.ReviewId == reviewId && requested.Contains(rn.NoticeId))
            .Select(rn => rn.NoticeId)
            .ToListAsync(cancellationToken);
        var existing = await _db.Notices
            .Where(n => requested.Contains(n.Id))
            .Select(n => n.Id)
            .ToListAsync(cancellationToken);

        var toAdd = existing.Except(alreadyIn).ToList();
        if (toAdd.Count == 0)
        {
            return alreadyIn.Count > 0
                ? OperationResult.Duplicate(alreadyIn.Count == 1 ? "That notice is already in the review." : "Those notices are already in the review.")
                : OperationResult.Invalid("The selected notices could not be found.");
        }

        var now = DateTime.UtcNow;
        foreach (var noticeId in toAdd)
        {
            _db.ReviewNotices.Add(new ReviewNotice { ReviewId = reviewId, NoticeId = noticeId, AddedAt = now });
        }

        review.UpdatedAt = now;

        var message = toAdd.Count == 1 ? "Added 1 notice to the review." : $"Added {toAdd.Count} notices to the review.";
        if (alreadyIn.Count > 0)
        {
            message += $" {alreadyIn.Count} already in the review (skipped).";
        }

        return await SaveAsync("The notices could not be added. They may already be in the review.", message, reviewId, cancellationToken);
    }

    public async Task<OperationResult> RemoveNoticeAsync(int reviewId, string ownerId, int noticeId, CancellationToken cancellationToken = default)
    {
        var review = await FindOwnedAsync(reviewId, ownerId, cancellationToken);
        var link = review == null ? null : await FindLinkAsync(reviewId, noticeId, cancellationToken);
        if (review == null || link == null)
        {
            return OperationResult.NotFound();
        }

        _db.ReviewNotices.Remove(link);
        review.UpdatedAt = DateTime.UtcNow;
        return await SaveAsync("The notice could not be removed. Please try again.", "Notice removed from the review.", reviewId, cancellationToken);
    }

    public async Task<OperationResult> UpdateNoticeAsync(int reviewId, string ownerId, int noticeId, ReviewNoticeInput input, CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(input.Relevance))
        {
            return OperationResult.Invalid("Please choose a valid relevance rating.");
        }

        var comment = (input.EmployeeComment ?? string.Empty).Trim();
        if (comment.Length > MaxCommentLength)
        {
            return OperationResult.Invalid($"A comment can be at most {MaxCommentLength} characters.");
        }

        var review = await FindOwnedAsync(reviewId, ownerId, cancellationToken);
        var link = review == null ? null : await FindLinkAsync(reviewId, noticeId, cancellationToken);
        if (review == null || link == null)
        {
            return OperationResult.NotFound();
        }

        link.Relevance = input.Relevance;
        link.EmployeeComment = comment;
        review.UpdatedAt = DateTime.UtcNow;
        return await SaveAsync("Your changes could not be saved. Please try again.", "Rating and comment saved.", reviewId, cancellationToken);
    }

    public async Task<OperationResult> SaveFindingsAsync(int reviewId, string ownerId, string? findings, CancellationToken cancellationToken = default)
    {
        var text = (findings ?? string.Empty).Trim();
        if (text.Length > MaxFindingsLength)
        {
            return OperationResult.Invalid($"Findings can be at most {MaxFindingsLength} characters.");
        }

        var review = await FindOwnedAsync(reviewId, ownerId, cancellationToken);
        if (review == null)
        {
            return OperationResult.NotFound();
        }

        review.Findings = text;
        review.UpdatedAt = DateTime.UtcNow;
        return await SaveAsync("The findings could not be saved. Please try again.", "Findings saved.", reviewId, cancellationToken);
    }

    public async Task<OperationResult> SetStatusAsync(int reviewId, string ownerId, ReviewStatus status, CancellationToken cancellationToken = default)
    {
        if (status is not (ReviewStatus.Draft or ReviewStatus.Closed))
        {
            return OperationResult.Invalid("A review can only be set to Draft or Closed. It becomes Shared when you share it with customers.");
        }

        var review = await FindOwnedAsync(reviewId, ownerId, cancellationToken);
        if (review == null)
        {
            return OperationResult.NotFound();
        }

        if (review.Status == ReviewStatus.Shared)
        {
            return OperationResult.Invalid("This review is shared with customers, so its status cannot be changed here. Manage it from the sharing page.");
        }

        review.Status = status;
        review.UpdatedAt = DateTime.UtcNow;
        return await SaveAsync("The status could not be changed. Please try again.", $"Review marked as {status}.", reviewId, cancellationToken);
    }

    /// <summary>Counts notices at each relevance level.</summary>
    internal static RelevanceSummary Summarise(IEnumerable<RelevanceRating> ratings)
    {
        var counts = ratings.GroupBy(r => r).ToDictionary(g => g.Key, g => g.Count());
        return new RelevanceSummary(
            counts.GetValueOrDefault(RelevanceRating.High),
            counts.GetValueOrDefault(RelevanceRating.Medium),
            counts.GetValueOrDefault(RelevanceRating.Low),
            counts.GetValueOrDefault(RelevanceRating.NotRated));
    }

    private static string? Validate(ReviewInput input)
    {
        if (string.IsNullOrWhiteSpace(input.Title))
        {
            return "Please give the review a title.";
        }

        if (input.Title.Trim().Length > MaxTitleLength)
        {
            return $"The title can be at most {MaxTitleLength} characters.";
        }

        if ((input.DeviceUnderReview ?? string.Empty).Trim().Length > MaxDeviceLength)
        {
            return $"The device name can be at most {MaxDeviceLength} characters.";
        }

        return (input.Description ?? string.Empty).Trim().Length > MaxDescriptionLength
            ? $"The description can be at most {MaxDescriptionLength} characters."
            : null;
    }

    /// <summary>Finds a review only if it belongs to the given employee.</summary>
    private Task<RiskReview?> FindOwnedAsync(int reviewId, string ownerId, CancellationToken cancellationToken) =>
        _db.RiskReviews.FirstOrDefaultAsync(r => r.Id == reviewId && r.CreatedById == ownerId, cancellationToken);

    private Task<ReviewNotice?> FindLinkAsync(int reviewId, int noticeId, CancellationToken cancellationToken) =>
        _db.ReviewNotices.FirstOrDefaultAsync(rn => rn.ReviewId == reviewId && rn.NoticeId == noticeId, cancellationToken);

    private async Task<OperationResult> SaveAsync(string failureMessage, string successMessage, int? id, CancellationToken cancellationToken) =>
        await TrySaveAsync(cancellationToken) ? OperationResult.Success(successMessage, id) : OperationResult.Failed(failureMessage);

    /// <summary>Saves pending changes, turning a database failure into false (and a log entry) instead of an exception.</summary>
    private async Task<bool> TrySaveAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Saving review changes failed.");
            return false;
        }
    }
}
