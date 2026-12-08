using Microsoft.AspNetCore.Mvc;

namespace Hms.Web.Services.Research;

public static class ControllerExtensions
{
    /// <summary>A friendly "not found" page that still returns HTTP 404, used instead of a blank NotFound() response.</summary>
    public static IActionResult NotFoundPage(this Controller controller, string message)
    {
        controller.Response.StatusCode = StatusCodes.Status404NotFound;
        return controller.View("~/Views/Search/NotFound.cshtml", message);
    }
}
