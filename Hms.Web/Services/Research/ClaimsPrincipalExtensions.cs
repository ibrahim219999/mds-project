using System.Security.Claims;
using Hms.Web.Auth;

namespace Hms.Web.Services.Research;

public static class ClaimsPrincipalExtensions
{
    public static string RequireUserId(this ClaimsPrincipal user) =>
        user.GetUserId() ?? throw new InvalidOperationException("No signed-in user.");
}
