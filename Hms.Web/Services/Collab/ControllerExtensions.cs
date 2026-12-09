using System.Security.Claims;
using Hms.Web.Auth;
using Microsoft.AspNetCore.Mvc;

namespace Hms.Web.Services.Collab;

public static class ControllerExtensions
{
    public static string RequireUserId(this ClaimsPrincipal user) =>
        user.GetUserId() ?? throw new InvalidOperationException("The request has no signed-in user.");

    public static ViewResult NotFoundPage(this Controller controller)
    {
        controller.Response.StatusCode = StatusCodes.Status404NotFound;
        return controller.View("~/Views/Portal/NotFound.cshtml");
    }
}
