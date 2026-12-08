using System.Security.Claims;
using Hms.Web.Auth;

namespace Hms.Web.Services.Research;

public static class ClaimsPrincipalExtensions
{
    /// <summary>The signed-in user's id. Only called behind [Authorize], so a missing id is a programming error.</summary>
    public static string RequireUserId(this ClaimsPrincipal user) =>
        user.GetUserId() ?? throw new InvalidOperationException("No signed-in user.");
}
