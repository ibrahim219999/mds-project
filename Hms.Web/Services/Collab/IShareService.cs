using Hms.Web.Models.ViewModels.Collab;

namespace Hms.Web.Services.Collab;

public enum ShareOutcome
{
    Shared,
    AlreadyShared,
    ReviewNotFound,
    CustomerNotFound,
    Failed
}

public enum RevokeOutcome
{
    Revoked,
    AlreadyRevoked,
    NotFound,
    Failed
}

public interface IShareService
{
    Task<ShareOutcome> ShareAsync(int reviewId, string customerId, string sharedById);

    Task<RevokeOutcome> RevokeAsync(int reviewId, int shareId, string revokedById);

    Task<ShareManageViewModel?> GetManageModelAsync(int reviewId, string employeeId);
}
