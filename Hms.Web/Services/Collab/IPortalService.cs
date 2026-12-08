using Hms.Web.Models.ViewModels.Collab;

namespace Hms.Web.Services.Collab;

/// <summary>Read-only data for the customer portal. Everything is limited to the customer's own active shares.</summary>
public interface IPortalService
{
    /// <summary>The customer's active shares, newest first.</summary>
    Task<IReadOnlyList<PortalIndexItem>> ListAsync(string customerId);

    /// <summary>The review as the customer may see it, or null when they hold no active share. Records a view in the audit log.</summary>
    Task<PortalReviewViewModel?> GetReviewAsync(int reviewId, string customerId);
}
