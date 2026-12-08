using Microsoft.AspNetCore.Mvc;

namespace Hms.Web.Controllers;

/// <summary>PLACEHOLDER from the Day-0 baseline. Member A replaces this file with the real controller.</summary>
public class ReviewsController : Controller
{
    public IActionResult Index() => View("~/Views/Shared/ComingSoon.cshtml", "Member A's branch (Research Workbench) provides this page.");
    [HttpGet("Reviews/Details/{id:int}")]
    public IActionResult Details() => View("~/Views/Shared/ComingSoon.cshtml", "Member A's branch (Research Workbench) provides this page.");
    public IActionResult Create() => View("~/Views/Shared/ComingSoon.cshtml", "Member A's branch (Research Workbench) provides this page.");
}
