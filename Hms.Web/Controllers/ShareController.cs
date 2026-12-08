using Microsoft.AspNetCore.Mvc;

namespace Hms.Web.Controllers;

/// <summary>PLACEHOLDER from the Day-0 baseline. Member B replaces this file with the real controller.</summary>
public class ShareController : Controller
{
    [HttpGet("Share/Manage/{reviewId:int}")]
    public IActionResult Manage(int reviewId) => View("~/Views/Shared/ComingSoon.cshtml", "Member B's branch (Access and Collaboration) provides this page.");
}
