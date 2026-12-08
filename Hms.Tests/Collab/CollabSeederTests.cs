using Hms.Web.Data.Seed;
using Hms.Web.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace Hms.Tests.Collab;

public class CollabSeederTests : IDisposable
{
    private readonly CollabFixture _f = new();

    public void Dispose() => _f.Dispose();

    // The seeder uses the demo ids, which the fixture shares.
    private Task RunAsync() => new CollabSeeder().SeedAsync(_f.Context, null!);

    [Fact]
    public async Task Seed_WithEmptyNotices_InsertsSixDemoNotices()
    {
        await RunAsync();

        var notices = await _f.NewContext().Notices.ToListAsync();
        Assert.Equal(6, notices.Count);
        Assert.All(notices, n => Assert.StartsWith("DEMO-", n.RecallNumber));
        Assert.Equal(3, notices.Select(n => n.RecallClass).Distinct().Count());
    }

    [Fact]
    public async Task Seed_CreatesSharedReviewForCustomer1AndPrivateDraft()
    {
        await RunAsync();

        using var db = _f.NewContext();
        var shared = await db.RiskReviews.Include(r => r.Shares).Include(r => r.ReviewNotices).SingleAsync(r => r.Title == CollabSeeder.SharedReviewTitle);
        var draft = await db.RiskReviews.Include(r => r.Shares).SingleAsync(r => r.Title == CollabSeeder.DraftReviewTitle);
        Assert.Equal(ReviewStatus.Shared, shared.Status);
        Assert.Equal(3, shared.ReviewNotices.Count);
        Assert.Equal(CollabFixture.Customer1, Assert.Single(shared.Shares).CustomerId);
        Assert.Equal(ReviewStatus.Draft, draft.Status);
        Assert.Empty(draft.Shares);
    }

    [Fact]
    public async Task Seed_HasCommentsFromBothRolesAndAnUnreadOne()
    {
        await RunAsync();

        var comments = await _f.NewContext().Comments.ToListAsync();
        Assert.Contains(comments, c => c.AuthorRole == "Customer");
        Assert.Contains(comments, c => c.AuthorRole == "Employee");
        Assert.Contains(comments, c => !c.IsRead);
    }

    [Fact]
    public async Task Seed_RunTwice_DoesNotDuplicateAnything()
    {
        await RunAsync();
        await RunAsync();

        using var db = _f.NewContext();
        Assert.Equal(6, await db.Notices.CountAsync());
        Assert.Equal(2, await db.RiskReviews.CountAsync());
        Assert.Equal(1, await db.Shares.CountAsync());
        Assert.Equal(3, await db.Comments.CountAsync());
    }

    [Fact]
    public async Task Seed_WhenNoticesAlreadyExist_ReusesThemInsteadOfAddingDemoNotices()
    {
        _f.Context.Notices.AddRange(_f.NewNotice(), _f.NewNotice(), _f.NewNotice());
        await _f.Context.SaveChangesAsync();

        await RunAsync();

        using var db = _f.NewContext();
        Assert.Equal(3, await db.Notices.CountAsync());
        Assert.DoesNotContain(await db.Notices.ToListAsync(), n => n.RecallNumber.StartsWith("DEMO-"));
        Assert.Equal(3, await db.ReviewNotices.CountAsync(rn => rn.Review!.Title == CollabSeeder.SharedReviewTitle));
    }

    [Fact]
    public async Task Seed_CustomerTwoHasNoAccessToEitherDemoReview()
    {
        await RunAsync();

        var access = new Hms.Web.Services.Collab.AccessPolicy(_f.NewContext());
        foreach (var review in await _f.NewContext().RiskReviews.ToListAsync())
        {
            Assert.False(await access.CanCustomerViewAsync(review.Id, CollabFixture.Customer2));
        }
    }
}
