using Hms.Web.Models.ViewModels.Collab;

namespace Hms.Web.Services.Collab;

public record NewCustomerRequest(string DisplayName, string Organisation, string Email, string Password);

public record AccountResult(bool Succeeded, IReadOnlyList<string> Errors, string? UserId = null);

public interface IUserAdminService
{
    Task<AccountResult> CreateCustomerAsync(NewCustomerRequest request, string? actorId);

    Task<IReadOnlyList<CustomerListItem>> ListCustomersAsync();
}
