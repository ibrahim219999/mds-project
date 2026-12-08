using Hms.Web.Data.Seed;
using Microsoft.EntityFrameworkCore;

namespace Hms.Web.Data;

/// <summary>Applies migrations then runs every registered seeder in order. Called once at startup.</summary>
public static class DatabaseInitialiser
{
    public static async Task InitialiseAsync(this IServiceProvider rootServices)
    {
        using var scope = rootServices.CreateScope();
        var services = scope.ServiceProvider;
        var db = services.GetRequiredService<AppDbContext>();

        await db.Database.MigrateAsync();

        foreach (var seeder in services.GetServices<IDataSeeder>().OrderBy(s => s.Order))
        {
            await seeder.SeedAsync(db, services);
        }
    }
}
