using Hms.Web.Models.Enums;
using Hms.Web.Models.ViewModels.Research;

namespace Hms.Web.Services.Research;

public interface IReviewService
{
    Task<IReadOnlyList<ReviewListItem>> ListAsync(string ownerId, CancellationToken cancellationToken = default);

    Task<ReviewDetailsViewModel?> GetDetailsAsync(int reviewId, string ownerId, CancellationToken cancellationToken = default);

    Task<ReviewInput?> GetInputAsync(int reviewId, string ownerId, CancellationToken cancellationToken = default);

    Task<OperationResult> CreateAsync(string ownerId, ReviewInput input, CancellationToken cancellationToken = default);

    Task<OperationResult> UpdateAsync(int reviewId, string ownerId, ReviewInput input, CancellationToken cancellationToken = default);

    Task<OperationResult> DeleteAsync(int reviewId, string ownerId, CancellationToken cancellationToken = default);

    Task<OperationResult> AddNoticesAsync(int reviewId, string ownerId, IEnumerable<int> noticeIds, CancellationToken cancellationToken = default);

    Task<OperationResult> RemoveNoticeAsync(int reviewId, string ownerId, int noticeId, CancellationToken cancellationToken = default);

    Task<OperationResult> UpdateNoticeAsync(int reviewId, string ownerId, int noticeId, ReviewNoticeInput input, CancellationToken cancellationToken = default);

    Task<OperationResult> SaveFindingsAsync(int reviewId, string ownerId, string? findings, CancellationToken cancellationToken = default);

    Task<OperationResult> SetStatusAsync(int reviewId, string ownerId, ReviewStatus status, CancellationToken cancellationToken = default);
}
