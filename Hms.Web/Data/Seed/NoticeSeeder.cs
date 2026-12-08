using Hms.Web.Models;
using Hms.Web.Models.Enums;
using Hms.Web.Services.Research;
using Microsoft.EntityFrameworkCore;

namespace Hms.Web.Data.Seed;

/// <summary>
/// Member A's seeder: imports the FDA dataset when the Notices table is empty, and adds one demo review
/// for the demo employee so the Reviews pages have something to show. Safe to run on every start.
/// </summary>
public class NoticeSeeder : IDataSeeder
{
    public const string DemoReviewTitle = "Demo: tracheal tube cuff recalls";
    private const string DemoEmployeeId = "emp-0001";
    private const string DemoProductCode = "BSK";

    private readonly INoticeSource _source;
    private readonly ILoggerFactory _loggerFactory;

    public NoticeSeeder(INoticeSource source, ILoggerFactory loggerFactory)
    {
        _source = source;
        _loggerFactory = loggerFactory;
    }

    public int Order => 10;

    public async Task SeedAsync(AppDbContext db, IServiceProvider services)
    {
        var logger = _loggerFactory.CreateLogger<NoticeSeeder>();

        if (!await db.Notices.AnyAsync())
        {
            try
            {
                var importer = new NoticeImporter(db, _source, _loggerFactory.CreateLogger<NoticeImporter>());
                await importer.ImportAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "The recall dataset could not be imported; the application will start without notices.");
                return;
            }
        }

        await SeedDemoReviewAsync(db);
    }

    private static async Task SeedDemoReviewAsync(AppDbContext db)
    {
        if (await db.RiskReviews.AnyAsync(r => r.Title == DemoReviewTitle)
            || !await db.Users.AnyAsync(u => u.Id == DemoEmployeeId))
        {
            return;
        }

        var notices = await db.Notices
            .Where(n => n.ProductCode == DemoProductCode)
            .OrderBy(n => n.RecallNumber)
            .Take(4)
            .ToListAsync();
        if (notices.Count == 0)
        {
            return;
        }

        var ratings = new[] { RelevanceRating.High, RelevanceRating.Medium, RelevanceRating.Low, RelevanceRating.NotRated };
        var review = new RiskReview
        {
            Title = DemoReviewTitle,
            DeviceUnderReview = "Inflatable tracheal tube cuffs",
            Description = "Example review created by the seeder. It shows how notices are selected, rated and commented.",
            Findings = "Seal failures on cuffed airway products recur across several firms. Worth a closer look at cuff inflation checks.",
            Status = ReviewStatus.Draft,
            CreatedById = DemoEmployeeId
        };

        for (var i = 0; i < notices.Count; i++)
        {
            review.ReviewNotices.Add(new ReviewNotice
            {
                Notice = notices[i],
                Relevance = ratings[i],
                EmployeeComment = i == 0 ? "Seal failure matches the cuff leak concern in this review." : string.Empty
            });
        }

        db.RiskReviews.Add(review);
        await db.SaveChangesAsync();
    }
}
