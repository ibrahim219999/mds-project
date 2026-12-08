using System.Text.Encodings.Web;
using Hms.Web.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace Hms.Web.Services.Collab;

/// <summary>
/// DevAuth handler that redirects instead of returning bare 401/403 responses, so wrong-role access shows the
/// same "access denied" page in development as it does with real cookie login.
/// </summary>
public class CollabDevAuthHandler : DevAuthHandler
{
    public CollabDevAuthHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
        : base(options, logger, encoder)
    {
    }

    protected override Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.Redirect("/Account/Login?ReturnUrl=" + Uri.EscapeDataString(Request.Path + Request.QueryString));
        return Task.CompletedTask;
    }

    protected override Task HandleForbiddenAsync(AuthenticationProperties properties)
    {
        Response.Redirect("/Account/AccessDenied");
        return Task.CompletedTask;
    }
}
