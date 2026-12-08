using Hms.Web.Models.Enums;
using Hms.Web.Models.ViewModels.Research;

namespace Hms.Web.Services.Research;

/// <summary>
/// Risk review rules (user stories US4 and US5). Every method takes the employee's id and only touches that
/// employee's reviews; anything else reports NotFound, so an id typed into the URL reveals nothing.
/// </summary>
public interface IReviewService
{
    Task<IReadOnlyList<ReviewListItem>> ListAsync(string ownerId, CancellationToken cancellationToken = default);

    Task<ReviewDetailsViewModel?> GetDetailsAsync(int reviewId, string ownerId, CancellationToken cancellationToken = default);

    Task<ReviewInput?> GetInputAsync(int reviewId, string ownerId, CancellationToken cancellationToken = default);

    Task<OperationResult> CreateAsync(string ownerId, ReviewInput input, CancellationToken cancellationToken = default);

    Task<OperationResult> UpdateAsync(int reviewId, string ownerId, ReviewInput input, CancellationToken cancellationToken = default);

    Task<OperationResult> DeleteAsync(int reviewId, string ownerId, CancellationToken cancellationToken = default);

    /// <summary>Adds notices to a review. Notices already in the review are skipped, never duplicated.</summary>
    Task<OperationResult> AddNoticesAsync(int reviewId, string ownerId, IEnumerable<int> noticeIds, CancellationToken cancellationToken = default);

    Task<OperationResult> RemoveNoticeAsync(int reviewId, string ownerId, int noticeId, CancellationToken cancellationToken = default);

    /// <summary>Saves the relevance rating and employee comment for one notice in a review.</summary>
    Task<OperationResult> UpdateNoticeAsync(int reviewId, string ownerId, int noticeId, ReviewNoticeInput input, CancellationToken cancellationToken = default);

    Task<OperationResult> SaveFindingsAsync(int reviewId, string ownerId, string? findings, CancellationToken cancellationToken = default);

    /// <summary>Sets Draft or Closed. Shared is set by the sharing feature only, and a shared review keeps its status.</summary>
    Task<OperationResult> SetStatusAsync(int reviewId, string ownerId, ReviewStatus status, CancellationToken cancellationToken = default);
}
