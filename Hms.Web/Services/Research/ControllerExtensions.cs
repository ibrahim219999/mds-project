using Microsoft.AspNetCore.Mvc;

namespace Hms.Web.Services.Research;

public static class ControllerExtensions
{
    public static IActionResult NotFoundPage(this Controller controller, string message)
    {
        controller.Response.StatusCode = StatusCodes.Status404NotFound;
        return controller.View("~/Views/Search/NotFound.cshtml", message);
    }
}
