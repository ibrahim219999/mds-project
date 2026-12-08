using Hms.Web.Data.Seed;
using Hms.Web.Services.Research;
using Hms.Web.Services.Research.Smart;

namespace Hms.Web.Extensions;

/// <summary>
/// MEMBER A's registration point (Research Workbench): services, seeders and options for notices,
/// search and reviews. Only Member A edits this file.
/// </summary>
public static class ResearchModule
{
    private const string DatasetPath = "Data/Seed/FDAdataset.xlsx";

    public static IServiceCollection AddResearchModule(this IServiceCollection services, IConfiguration config)
    {
        services.AddScoped<INoticeSource>(provider =>
            ExcelNoticeSource.FromFile(Path.Combine(provider.GetRequiredService<IWebHostEnvironment>().ContentRootPath, DatasetPath)));
        services.AddScoped<IDataSeeder, NoticeSeeder>();

        services.AddSingleton(SynonymDictionary.Default);
        services.AddSingleton<NoticeIndexCache>();

        services.AddScoped<ISearchService, SearchService>();
        services.AddScoped<ISmartSearchService, SmartSearchService>();
        services.AddScoped<INoticeService, NoticeService>();
        services.AddScoped<IReviewService, ReviewService>();
        services.AddScoped<ISavedSearchService, SavedSearchService>();

        return services;
    }
}
