using System.Diagnostics;
using Hms.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Hms.Web.Controllers;

/// <summary>Landing page and error page (shared).</summary>
public class HomeController : Controller
{
    public IActionResult Index() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
