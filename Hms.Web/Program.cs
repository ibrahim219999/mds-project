using Hms.Web.Data;
using Hms.Web.Data.Seed;
using Hms.Web.Extensions;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? "Data Source=" + Path.Combine(builder.Environment.ContentRootPath, "hms.db");
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

builder.Services.AddScoped<IDataSeeder, IdentitySeeder>();

builder.Services.AddResearchModule(builder.Configuration);
builder.Services.AddCollabModule(builder.Configuration);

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

await app.Services.InitialiseAsync();

app.Run();

public partial class Program
{
}
