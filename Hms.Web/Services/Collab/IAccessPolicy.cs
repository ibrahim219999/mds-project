namespace Hms.Web.Services.Collab;

/// <summary>
/// The single place that decides who may see or manage a review. Every customer-facing read and every
/// employee-side sharing action goes through this rule.
/// </summary>
public interface IAccessPolicy
{
    /// <summary>True only when this exact customer holds an active (non-revoked) share of the review.</summary>
    Task<bool> CanCustomerViewAsync(int reviewId, string? customerId);

    /// <summary>True only when the employee created the review.</summary>
    Task<bool> IsReviewOwnerAsync(int reviewId, string? employeeId);
}
