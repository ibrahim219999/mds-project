using Hms.Web.Auth;
using Hms.Web.Data;
using Hms.Web.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;

namespace Hms.Web.Extensions;

/// <summary>
/// MEMBER B's registration point (Access and Collaboration): Identity, authorisation policies, sharing,
/// comments and report services. Only Member B edits this file after the Day-0 baseline.
/// </summary>
public static class CollabModule
{
    public static IServiceCollection AddCollabModule(this IServiceCollection services, IConfiguration config)
    {
        services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Password.RequiredLength = 8;
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

        services.ConfigureApplicationCookie(options =>
        {
            options.LoginPath = "/Account/Login";
            options.AccessDeniedPath = "/Account/AccessDenied";
        });

        services.AddAuthorization(options =>
        {
            options.AddPolicy(Policies.EmployeeOnly, p => p.RequireRole(Roles.Employee));
            options.AddPolicy(Policies.CustomerOnly, p => p.RequireRole(Roles.Customer));
        });

        // DevAuth replaces cookie login while Auth:UseDevAuth is true (Phase 1). Set it to false to use real login.
        if (config.GetValue<bool>("Auth:UseDevAuth"))
        {
            services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = DevAuthHandler.SchemeName;
                    options.DefaultChallengeScheme = DevAuthHandler.SchemeName;
                    options.DefaultScheme = DevAuthHandler.SchemeName;
                })
                .AddScheme<AuthenticationSchemeOptions, DevAuthHandler>(DevAuthHandler.SchemeName, _ => { });
        }

        return services;
    }
}
