using Hms.Web.Auth;
using Microsoft.AspNetCore.Mvc;

namespace Hms.Web.Controllers;

/// <summary>Development helper: switch which demo user DevAuth signs you in as. 404 when DevAuth is off.</summary>
public class DevController : Controller
{
    private readonly IConfiguration _config;

    public DevController(IConfiguration config) => _config = config;

    [HttpGet("/Dev/As/{key}")]
    public IActionResult As(string key, string? returnUrl)
    {
        if (!_config.GetValue<bool>("Auth:UseDevAuth"))
        {
            return NotFound();
        }

        var demo = DemoUsers.FindByKey(key);
        if (demo == null)
        {
            return NotFound();
        }

        Response.Cookies.Append(DevAuthHandler.CookieName, demo.Key, new CookieOptions { HttpOnly = true, SameSite = SameSiteMode.Lax });
        var target = !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : "/";
        return LocalRedirect(target);
    }
}
