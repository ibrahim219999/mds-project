using Hms.Web.Models.ViewModels.Collab;

namespace Hms.Web.Services.Collab;

/// <summary>Result of an attempt to share a review.</summary>
public enum ShareOutcome
{
    Shared,
    AlreadyShared,
    ReviewNotFound,
    CustomerNotFound,
    Failed
}

/// <summary>Result of an attempt to revoke a share.</summary>
public enum RevokeOutcome
{
    Revoked,
    AlreadyRevoked,
    NotFound,
    Failed
}

/// <summary>Sharing a review with customers and withdrawing access again.</summary>
public interface IShareService
{
    /// <summary>Gives the customer access. Only the review's creator can share it; sharing twice is harmless.</summary>
    Task<ShareOutcome> ShareAsync(int reviewId, string customerId, string sharedById);

    /// <summary>Withdraws access. Only the review's creator can revoke.</summary>
    Task<RevokeOutcome> RevokeAsync(int reviewId, int shareId, string revokedById);

    /// <summary>The data for the manage page, or null when the review does not exist or is not the employee's.</summary>
    Task<ShareManageViewModel?> GetManageModelAsync(int reviewId, string employeeId);
}
