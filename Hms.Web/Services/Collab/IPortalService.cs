using Hms.Web.Models.ViewModels.Collab;

namespace Hms.Web.Services.Collab;

public interface IPortalService
{
    Task<IReadOnlyList<PortalIndexItem>> ListAsync(string customerId);

    Task<PortalReviewViewModel?> GetReviewAsync(int reviewId, string customerId);
}
