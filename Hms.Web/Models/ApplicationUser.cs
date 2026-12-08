using Microsoft.AspNetCore.Identity;

namespace Hms.Web.Models;

/// <summary>Application user (Employee or Customer). The role is held in the Identity role tables.</summary>
public class ApplicationUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>Company (employee) or customer organisation.</summary>
    public string Organisation { get; set; } = string.Empty;
}
