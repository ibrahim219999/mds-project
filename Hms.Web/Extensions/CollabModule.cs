using Hms.Web.Auth;
using Hms.Web.Data;
using Hms.Web.Data.Seed;
using Hms.Web.Models;
using Hms.Web.Services.Collab;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection.Extensions;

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
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

        services.ConfigureApplicationCookie(options =>
        {
            options.LoginPath = "/Account/Login";
            options.AccessDeniedPath = "/Account/AccessDenied";
            options.Cookie.HttpOnly = true;
            options.Cookie.SameSite = SameSiteMode.Lax;
            options.ExpireTimeSpan = TimeSpan.FromHours(8);
            options.SlidingExpiration = true;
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
                .AddScheme<AuthenticationSchemeOptions, CollabDevAuthHandler>(DevAuthHandler.SchemeName, _ => { });
        }

        services.TryAddSingleton(TimeProvider.System);
        services.AddTransient<IStartupFilter, SecurityHeadersStartupFilter>();

        services.AddScoped<IAuditService, AuditService>();
        services.AddScoped<IAccessPolicy, AccessPolicy>();
        services.AddScoped<IShareService, ShareService>();
        services.AddScoped<ICommentService, CommentService>();
        services.AddScoped<IPortalService, PortalService>();
        services.AddScoped<IFeedbackService, FeedbackService>();
        services.AddScoped<IReportPdfRenderer, ReportPdfRenderer>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IUserAdminService, UserAdminService>();

        services.AddScoped<IDataSeeder, CollabSeeder>();

        return services;
    }
}
