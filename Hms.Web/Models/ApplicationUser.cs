using Microsoft.AspNetCore.Identity;

namespace Hms.Web.Models;

public class ApplicationUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;

    public string Organisation { get; set; } = string.Empty;
}
