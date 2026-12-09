namespace Hms.Web.Services.Collab;

public interface IAccessPolicy
{
    Task<bool> CanCustomerViewAsync(int reviewId, string? customerId);

    Task<bool> IsReviewOwnerAsync(int reviewId, string? employeeId);
}
