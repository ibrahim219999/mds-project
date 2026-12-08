using Hms.Web.Models.Enums;
using Hms.Web.Services.Collab;
using Microsoft.EntityFrameworkCore;

namespace Hms.Tests.Collab;

public class ShareServiceTests : IDisposable
{
    private readonly CollabFixture _f = new();

    public void Dispose() => _f.Dispose();

    [Fact]
    public async Task Share_CreatesActiveShare()
    {
        var review = _f.AddReview();

        var outcome = await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer1, CollabFixture.Employee);

        Assert.Equal(ShareOutcome.Shared, outcome);
        var share = await _f.NewContext().Shares.SingleAsync();
        Assert.Equal(CollabFixture.Customer1, share.CustomerId);
        Assert.Equal(CollabFixture.Employee, share.SharedById);
        Assert.True(share.IsActive);
        Assert.Equal(_f.Clock.GetUtcNow().UtcDateTime, share.SharedAt);
    }

    [Fact]
    public async Task Share_FirstShare_MovesDraftToShared()
    {
        var review = _f.AddReview(status: ReviewStatus.Draft);

        await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer1, CollabFixture.Employee);

        Assert.Equal(ReviewStatus.Shared, (await _f.NewContext().RiskReviews.SingleAsync()).Status);
    }

    [Fact]
    public async Task Share_ClosedReview_StaysClosed()
    {
        var review = _f.AddReview(status: ReviewStatus.Closed);

        var outcome = await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer1, CollabFixture.Employee);

        Assert.Equal(ShareOutcome.Shared, outcome);
        Assert.Equal(ReviewStatus.Closed, (await _f.NewContext().RiskReviews.SingleAsync()).Status);
    }

    [Fact]
    public async Task Share_Twice_IsIdempotent()
    {
        var review = _f.AddReview();
        await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer1, CollabFixture.Employee);

        var second = await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer1, CollabFixture.Employee);

        Assert.Equal(ShareOutcome.AlreadyShared, second);
        Assert.Equal(1, await _f.NewContext().Shares.CountAsync());
        Assert.Equal(1, await _f.NewContext().AuditLogs.CountAsync(a => a.Action == AuditActions.ShareCreated));
    }

    [Fact]
    public async Task Share_ByEmployeeWhoDidNotCreateReview_IsRejected()
    {
        var review = _f.AddReview(ownerId: CollabFixture.Employee);

        var outcome = await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer1, CollabFixture.OtherEmployee);

        Assert.Equal(ShareOutcome.ReviewNotFound, outcome);
        Assert.Empty(await _f.NewContext().Shares.ToListAsync());
    }

    [Fact]
    public async Task Share_UnknownReview_ReturnsReviewNotFound()
    {
        var outcome = await _f.Shares.ShareAsync(999, CollabFixture.Customer1, CollabFixture.Employee);

        Assert.Equal(ShareOutcome.ReviewNotFound, outcome);
    }

    [Theory]
    [InlineData(CollabFixture.OtherEmployee)]
    [InlineData("nobody")]
    public async Task Share_WithNonCustomer_IsRejected(string targetId)
    {
        var review = _f.AddReview();

        var outcome = await _f.Shares.ShareAsync(review.Id, targetId, CollabFixture.Employee);

        Assert.Equal(ShareOutcome.CustomerNotFound, outcome);
        Assert.Empty(await _f.NewContext().Shares.ToListAsync());
    }

    [Fact]
    public async Task Share_AfterRevoke_CreatesNewActiveRowAndKeepsHistory()
    {
        var review = _f.AddReview();
        await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer1, CollabFixture.Employee);
        var first = await _f.NewContext().Shares.SingleAsync();
        await _f.Shares.RevokeAsync(review.Id, first.Id, CollabFixture.Employee);

        var outcome = await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer1, CollabFixture.Employee);

        Assert.Equal(ShareOutcome.Shared, outcome);
        var rows = await _f.NewContext().Shares.OrderBy(s => s.Id).ToListAsync();
        Assert.Equal(2, rows.Count);
        Assert.NotNull(rows[0].RevokedAt);
        Assert.Null(rows[1].RevokedAt);
    }

    [Fact]
    public async Task Revoke_SetsRevokedAtAndReturnsDraftWhenLastShareGoes()
    {
        var review = _f.AddReview();
        await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer1, CollabFixture.Employee);
        var share = await _f.NewContext().Shares.SingleAsync();
        _f.Clock.Advance(TimeSpan.FromHours(1));

        var outcome = await _f.Shares.RevokeAsync(review.Id, share.Id, CollabFixture.Employee);

        Assert.Equal(RevokeOutcome.Revoked, outcome);
        using var check = _f.NewContext();
        Assert.Equal(_f.Clock.GetUtcNow().UtcDateTime, (await check.Shares.SingleAsync()).RevokedAt);
        Assert.Equal(ReviewStatus.Draft, (await check.RiskReviews.SingleAsync()).Status);
    }

    [Fact]
    public async Task Revoke_WhileAnotherCustomerHasAccess_KeepsStatusShared()
    {
        var review = _f.AddReview();
        await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer1, CollabFixture.Employee);
        await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer2, CollabFixture.Employee);
        var first = await _f.NewContext().Shares.FirstAsync(s => s.CustomerId == CollabFixture.Customer1);

        await _f.Shares.RevokeAsync(review.Id, first.Id, CollabFixture.Employee);

        Assert.Equal(ReviewStatus.Shared, (await _f.NewContext().RiskReviews.SingleAsync()).Status);
    }

    [Fact]
    public async Task Revoke_ClosedReview_StaysClosed()
    {
        var review = _f.AddReview(status: ReviewStatus.Closed);
        await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer1, CollabFixture.Employee);
        var share = await _f.NewContext().Shares.SingleAsync();

        await _f.Shares.RevokeAsync(review.Id, share.Id, CollabFixture.Employee);

        Assert.Equal(ReviewStatus.Closed, (await _f.NewContext().RiskReviews.SingleAsync()).Status);
    }

    [Fact]
    public async Task Revoke_UnknownShare_ReturnsNotFound()
    {
        var review = _f.AddReview();

        Assert.Equal(RevokeOutcome.NotFound, await _f.Shares.RevokeAsync(review.Id, 12345, CollabFixture.Employee));
    }

    [Fact]
    public async Task Revoke_ShareOfAnotherReview_ReturnsNotFound()
    {
        var mine = _f.AddReview("Mine");
        var other = _f.AddReview("Other");
        await _f.Shares.ShareAsync(other.Id, CollabFixture.Customer1, CollabFixture.Employee);
        var share = await _f.NewContext().Shares.SingleAsync();

        var outcome = await _f.Shares.RevokeAsync(mine.Id, share.Id, CollabFixture.Employee);

        Assert.Equal(RevokeOutcome.NotFound, outcome);
        Assert.Null((await _f.NewContext().Shares.SingleAsync()).RevokedAt);
    }

    [Fact]
    public async Task Revoke_ByNonOwner_ReturnsNotFoundAndChangesNothing()
    {
        var review = _f.AddReview();
        await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer1, CollabFixture.Employee);
        var share = await _f.NewContext().Shares.SingleAsync();

        var outcome = await _f.Shares.RevokeAsync(review.Id, share.Id, CollabFixture.OtherEmployee);

        Assert.Equal(RevokeOutcome.NotFound, outcome);
        Assert.Null((await _f.NewContext().Shares.SingleAsync()).RevokedAt);
    }

    [Fact]
    public async Task Revoke_Twice_ReportsAlreadyRevoked()
    {
        var review = _f.AddReview();
        await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer1, CollabFixture.Employee);
        var share = await _f.NewContext().Shares.SingleAsync();
        await _f.Shares.RevokeAsync(review.Id, share.Id, CollabFixture.Employee);

        var second = await _f.Shares.RevokeAsync(review.Id, share.Id, CollabFixture.Employee);

        Assert.Equal(RevokeOutcome.AlreadyRevoked, second);
    }

    [Fact]
    public async Task ShareAndRevoke_AreWrittenToTheAuditLog()
    {
        var review = _f.AddReview();
        await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer1, CollabFixture.Employee);
        var share = await _f.NewContext().Shares.SingleAsync();
        await _f.Shares.RevokeAsync(review.Id, share.Id, CollabFixture.Employee);

        var log = await _f.NewContext().AuditLogs.OrderBy(a => a.Id).ToListAsync();

        Assert.Equal(new[] { AuditActions.ShareCreated, AuditActions.ShareRevoked }, log.Select(a => a.Action));
        Assert.All(log, a =>
        {
            Assert.Equal(CollabFixture.Employee, a.UserId);
            Assert.Equal(review.Id, a.ReviewId);
        });
    }

    [Fact]
    public async Task GetManageModel_SplitsActiveAndRevokedAndOffersOnlyUnsharedCustomers()
    {
        var review = _f.AddReview();
        await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer1, CollabFixture.Employee);
        await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer2, CollabFixture.Employee);
        var second = await _f.NewContext().Shares.FirstAsync(s => s.CustomerId == CollabFixture.Customer2);
        await _f.Shares.RevokeAsync(review.Id, second.Id, CollabFixture.Employee);

        var model = await _f.Shares.GetManageModelAsync(review.Id, CollabFixture.Employee);

        Assert.NotNull(model);
        Assert.Single(model!.ActiveShares);
        Assert.Single(model.RevokedShares);
        var offered = Assert.Single(model.AvailableCustomers);
        Assert.Equal(CollabFixture.Customer2, offered.Id);
    }

    [Fact]
    public async Task GetManageModel_ForNonOwner_ReturnsNull()
    {
        var review = _f.AddReview();

        Assert.Null(await _f.Shares.GetManageModelAsync(review.Id, CollabFixture.OtherEmployee));
    }
}
