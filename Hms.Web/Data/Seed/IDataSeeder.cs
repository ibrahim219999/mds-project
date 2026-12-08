namespace Hms.Web.Data.Seed;

/// <summary>
/// Extension point for seeding. Each member registers their own seeder(s) in their own module file
/// (Extensions/ResearchModule.cs or CollabModule.cs). Seeders run in ascending Order and must be idempotent.
/// </summary>
public interface IDataSeeder
{
    /// <summary>0 = identity (shared), 10-19 = Research (A), 20-29 = Collaboration (B).</summary>
    int Order { get; }

    Task SeedAsync(AppDbContext db, IServiceProvider services);
}
