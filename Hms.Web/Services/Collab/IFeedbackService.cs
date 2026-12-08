using Hms.Web.Models.ViewModels.Collab;

namespace Hms.Web.Services.Collab;

/// <summary>Data for the employee's feedback pages (customer comments, unread counts, replies).</summary>
public interface IFeedbackService
{
    /// <summary>The employee's reviews that are shared or have comments, with unread counts, most recent activity first.</summary>
    Task<IReadOnlyList<FeedbackIndexItem>> GetOverviewAsync(string employeeId);

    /// <summary>The full comment thread of one review, or null when the review is not the employee's.</summary>
    Task<FeedbackReviewViewModel?> GetReviewAsync(int reviewId, string employeeId);
}
