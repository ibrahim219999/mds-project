using Hms.Web.Auth;
using Hms.Web.Models;
using Microsoft.AspNetCore.Identity;

namespace Hms.Web.Data.Seed;

/// <summary>Shared seeder: creates the two roles and three demo accounts used by both members and by DevAuth.</summary>
public class IdentitySeeder : IDataSeeder
{
    public int Order => 0;

    public async Task SeedAsync(AppDbContext db, IServiceProvider services)
    {
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        var users = services.GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var role in new[] { Roles.Employee, Roles.Customer })
        {
            if (!await roles.RoleExistsAsync(role))
            {
                await roles.CreateAsync(new IdentityRole(role));
            }
        }

        foreach (var demo in DemoUsers.All)
        {
            if (await users.FindByIdAsync(demo.Id) != null)
            {
                continue;
            }

            var user = new ApplicationUser
            {
                Id = demo.Id,
                UserName = demo.Email,
                Email = demo.Email,
                EmailConfirmed = true,
                DisplayName = demo.DisplayName,
                Organisation = demo.Organisation
            };

            var result = await users.CreateAsync(user, DemoUsers.Password);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException("Could not seed " + demo.Email + ": " + string.Join("; ", result.Errors.Select(e => e.Description)));
            }

            await users.AddToRoleAsync(user, demo.Role);
        }
    }
}
