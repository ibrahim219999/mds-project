using Hms.Web.Data.Seed;
using Hms.Web.Services.Research;
using Hms.Web.Services.Research.Smart;

namespace Hms.Web.Extensions;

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
