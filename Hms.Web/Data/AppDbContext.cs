using Hms.Web.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Hms.Web.Data;

/// <summary>
/// Single database context for the whole application. Entity mapping lives in Data/Configurations,
/// one class per entity, so the two team members never edit the same file.
/// </summary>
public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Notice> Notices => Set<Notice>();
    public DbSet<RiskReview> RiskReviews => Set<RiskReview>();
    public DbSet<ReviewNotice> ReviewNotices => Set<ReviewNotice>();
    public DbSet<SavedSearch> SavedSearches => Set<SavedSearch>();
    public DbSet<Share> Shares => Set<Share>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
