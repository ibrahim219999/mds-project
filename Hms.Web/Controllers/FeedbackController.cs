using Microsoft.AspNetCore.Mvc;

namespace Hms.Web.Controllers;

/// <summary>PLACEHOLDER from the Day-0 baseline. Member B replaces this file with the real controller.</summary>
public class FeedbackController : Controller
{
    [HttpGet("Feedback/Review/{reviewId:int}")]
    public IActionResult Review(int reviewId) => View("~/Views/Shared/ComingSoon.cshtml", "Member B's branch (Access and Collaboration) provides this page.");
}
