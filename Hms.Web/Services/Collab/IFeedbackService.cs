using Hms.Web.Models.ViewModels.Collab;

namespace Hms.Web.Services.Collab;

public interface IFeedbackService
{
    Task<IReadOnlyList<FeedbackIndexItem>> GetOverviewAsync(string employeeId);

    Task<FeedbackReviewViewModel?> GetReviewAsync(int reviewId, string employeeId);
}
