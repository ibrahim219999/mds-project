using Microsoft.AspNetCore.Mvc;

namespace Hms.Web.Controllers;

/// <summary>PLACEHOLDER from the Day-0 baseline. Member B replaces this file with the real controller.</summary>
public class PortalController : Controller
{
    public IActionResult Index() => View("~/Views/Shared/ComingSoon.cshtml", "Member B's branch (Access and Collaboration) provides this page.");
    [HttpGet("Portal/Review/{id:int}")]
    public IActionResult Review() => View("~/Views/Shared/ComingSoon.cshtml", "Member B's branch (Access and Collaboration) provides this page.");
}
