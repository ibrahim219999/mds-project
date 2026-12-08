using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace Hms.Web.Auth;

/// <summary>
/// Development-only authentication. Signs every request in as one of the demo users, chosen by the
/// "hms-dev-user" cookie (set by /Dev/As/{key}); defaults to the employee. Enabled by Auth:UseDevAuth.
/// It lets each member build and test their slice without waiting for real login to be finished.
/// </summary>
public class DevAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string SchemeName = "DevAuth";
    public const string CookieName = "hms-dev-user";

    public DevAuthHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
        : base(options, logger, encoder)
    {
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        Request.Cookies.TryGetValue(CookieName, out var key);
        var demo = DemoUsers.FindByKey(key) ?? DemoUsers.Employee;

        var identity = new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, demo.Id),
            new Claim(ClaimTypes.Name, demo.Email),
            new Claim("DisplayName", demo.DisplayName),
            new Claim(ClaimTypes.Role, demo.Role)
        }, SchemeName);

        var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), SchemeName);
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
