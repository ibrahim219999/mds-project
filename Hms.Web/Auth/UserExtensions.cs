using System.Security.Claims;

namespace Hms.Web.Auth;

public static class UserExtensions
{
    public static string? GetUserId(this ClaimsPrincipal user) => user.FindFirstValue(ClaimTypes.NameIdentifier);

    public static bool IsEmployee(this ClaimsPrincipal user) => user.IsInRole(Roles.Employee);

    public static bool IsCustomer(this ClaimsPrincipal user) => user.IsInRole(Roles.Customer);
}
