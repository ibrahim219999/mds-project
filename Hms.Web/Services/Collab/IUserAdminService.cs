using Hms.Web.Models.ViewModels.Collab;

namespace Hms.Web.Services.Collab;

/// <summary>Details for a new customer account. The role is not part of the request on purpose.</summary>
public record NewCustomerRequest(string DisplayName, string Organisation, string Email, string Password);

/// <summary>Outcome of creating an account.</summary>
public record AccountResult(bool Succeeded, IReadOnlyList<string> Errors, string? UserId = null);

/// <summary>Customer account management (self-registration and employee-created accounts).</summary>
public interface IUserAdminService
{
    /// <summary>Creates an account that is always in the Customer role. actorId is the employee creating it, or null for self-registration.</summary>
    Task<AccountResult> CreateCustomerAsync(NewCustomerRequest request, string? actorId);

    /// <summary>All customer accounts with their number of active shares.</summary>
    Task<IReadOnlyList<CustomerListItem>> ListCustomersAsync();
}
