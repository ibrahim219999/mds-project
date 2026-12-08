using Hms.Web.Data;
using Hms.Web.Data.Seed;
using Hms.Web.Extensions;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// SQLite file lives in the content root unless a connection string overrides it.
var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? "Data Source=" + Path.Combine(builder.Environment.ContentRootPath, "hms.db");
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

// Shared seeder (roles + demo accounts).
builder.Services.AddScoped<IDataSeeder, IdentitySeeder>();

// One registration point per member; each member edits only their own file.
builder.Services.AddResearchModule(builder.Configuration);   // Member A
builder.Services.AddCollabModule(builder.Configuration);     // Member B

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Apply migrations and run seeders before accepting requests.
await app.Services.InitialiseAsync();

app.Run();

/// <summary>Exposes the entry point to the test project.</summary>
public partial class Program
{
}
