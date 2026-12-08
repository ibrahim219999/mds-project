using System.Security.Claims;
using Hms.Web.Auth;
using Microsoft.AspNetCore.Mvc;

namespace Hms.Web.Services.Collab;

/// <summary>Small helpers shared by the Collaboration controllers.</summary>
public static class ControllerExtensions
{
    /// <summary>The signed-in user's id. Actions are behind [Authorize], so a missing id is a programming error.</summary>
    public static string RequireUserId(this ClaimsPrincipal user) =>
        user.GetUserId() ?? throw new InvalidOperationException("The request has no signed-in user.");

    /// <summary>
    /// A friendly 404 page. Used for "not yours" as well as "does not exist" so the response never reveals
    /// whether a review is there.
    /// </summary>
    public static ViewResult NotFoundPage(this Controller controller)
    {
        controller.Response.StatusCode = StatusCodes.Status404NotFound;
        return controller.View("~/Views/Portal/NotFound.cshtml");
    }
}
