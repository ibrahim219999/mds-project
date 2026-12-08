using Hms.Web.Services.Collab;
using Microsoft.EntityFrameworkCore;

namespace Hms.Tests.Collab;

public class AuditServiceTests : IDisposable
{
    private readonly CollabFixture _f = new();

    public void Dispose() => _f.Dispose();

    [Fact]
    public async Task Log_SavesEntryWithUtcTimestamp()
    {
        var review = _f.AddReview();

        await _f.Audit.LogAsync(CollabFixture.Employee, AuditActions.ReviewViewed, review.Id, "details");

        var entry = await _f.NewContext().AuditLogs.SingleAsync();
        Assert.Equal(AuditActions.ReviewViewed, entry.Action);
        Assert.Equal(_f.Clock.GetUtcNow().UtcDateTime, entry.Timestamp);
    }

    [Fact]
    public async Task Log_LongDetails_AreTruncatedToTheColumnLimit()
    {
        await _f.Audit.LogAsync(CollabFixture.Employee, AuditActions.CommentAdded, null, new string('x', 5000));

        Assert.Equal(1000, (await _f.NewContext().AuditLogs.SingleAsync()).Details.Length);
    }

    [Fact]
    public async Task Record_DoesNotSaveUntilTheCallerSaves()
    {
        _f.Audit.Record(CollabFixture.Employee, AuditActions.ShareCreated, null, "staged");

        Assert.Empty(await _f.NewContext().AuditLogs.ToListAsync());
        await _f.Context.SaveChangesAsync();
        Assert.Single(await _f.NewContext().AuditLogs.ToListAsync());
    }

    [Fact]
    public async Task GetPage_OnlyShowsEntriesForOwnReviewsOrOwnActions()
    {
        var mine = _f.AddReview("Mine");
        var theirs = _f.AddReview("Theirs", CollabFixture.OtherEmployee);
        await _f.Audit.LogAsync(CollabFixture.Customer1, AuditActions.ReviewViewed, mine.Id, "customer viewed mine");
        await _f.Audit.LogAsync(CollabFixture.Customer1, AuditActions.ReviewViewed, theirs.Id, "customer viewed theirs");
        await _f.Audit.LogAsync(CollabFixture.Employee, AuditActions.CustomerCreated, null, "own action");

        var page = await _f.Audit.GetPageAsync(CollabFixture.Employee, null, 1);

        Assert.Equal(2, page.TotalEntries);
        Assert.DoesNotContain(page.Entries, e => e.Details.Contains("theirs"));
    }

    [Fact]
    public async Task GetPage_FilterByAnotherEmployeesReview_ReturnsNothing()
    {
        var theirs = _f.AddReview("Theirs", CollabFixture.OtherEmployee);
        await _f.Audit.LogAsync(CollabFixture.Customer1, AuditActions.ReviewViewed, theirs.Id, "x");

        var page = await _f.Audit.GetPageAsync(CollabFixture.Employee, theirs.Id, 1);

        Assert.Empty(page.Entries);
    }

    [Fact]
    public async Task GetPage_PagesNewestFirstAndClampsThePageNumber()
    {
        var review = _f.AddReview();
        for (var i = 1; i <= 25; i++)
        {
            _f.Clock.Advance(TimeSpan.FromMinutes(1));
            await _f.Audit.LogAsync(CollabFixture.Customer1, AuditActions.ReviewViewed, review.Id, "entry " + i);
        }

        var first = await _f.Audit.GetPageAsync(CollabFixture.Employee, review.Id, 1, 10);
        var beyond = await _f.Audit.GetPageAsync(CollabFixture.Employee, review.Id, 99, 10);

        Assert.Equal(3, first.PageCount);
        Assert.Equal("entry 25", first.Entries[0].Details);
        Assert.Equal(10, first.Entries.Count);
        Assert.Equal(3, beyond.Page);
        Assert.Equal(5, beyond.Entries.Count);
        Assert.Equal("Chris Customer", first.Entries[0].UserName);
    }
}
