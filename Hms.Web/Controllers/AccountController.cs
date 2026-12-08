using Microsoft.AspNetCore.Mvc;

namespace Hms.Web.Controllers;

/// <summary>PLACEHOLDER from the Day-0 baseline. Member B replaces this file with the real controller.</summary>
public class AccountController : Controller
{
    public IActionResult Login() => View("~/Views/Shared/ComingSoon.cshtml", "Member B's branch (Access and Collaboration) provides this page.");
    public IActionResult Register() => View("~/Views/Shared/ComingSoon.cshtml", "Member B's branch (Access and Collaboration) provides this page.");
    public IActionResult AccessDenied() => View("~/Views/Shared/ComingSoon.cshtml", "Member B's branch (Access and Collaboration) provides this page.");
}
