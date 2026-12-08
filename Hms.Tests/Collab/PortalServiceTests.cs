using Hms.Web.Auth;
using Hms.Web.Models.Enums;
using Hms.Web.Services.Collab;
using Microsoft.EntityFrameworkCore;

namespace Hms.Tests.Collab;

public class PortalServiceTests : IDisposable
{
    private readonly CollabFixture _f = new();

    public void Dispose() => _f.Dispose();

    [Fact]
    public async Task List_ReturnsOnlyTheCustomersOwnActiveShares()
    {
        var forOne = _f.AddReview("For one");
        var forTwo = _f.AddReview("For two");
        var forBoth = _f.AddReview("For both");
        _f.AddReview("Private");
        await _f.Shares.ShareAsync(forOne.Id, CollabFixture.Customer1, CollabFixture.Employee);
        await _f.Shares.ShareAsync(forTwo.Id, CollabFixture.Customer2, CollabFixture.Employee);
        await _f.Shares.ShareAsync(forBoth.Id, CollabFixture.Customer1, CollabFixture.Employee);
        await _f.Shares.ShareAsync(forBoth.Id, CollabFixture.Customer2, CollabFixture.Employee);

        var list = await _f.Portal.ListAsync(CollabFixture.Customer1);

        Assert.Equal(new[] { "For both", "For one" }.OrderBy(t => t), list.Select(i => i.Title).OrderBy(t => t));
    }

    [Fact]
    public async Task List_ExcludesRevokedShares()
    {
        var review = _f.AddReview();
        await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer1, CollabFixture.Employee);
        await _f.Shares.RevokeAsync(review.Id, _f.Context.Shares.Single().Id, CollabFixture.Employee);

        Assert.Empty(await _f.Portal.ListAsync(CollabFixture.Customer1));
    }

    [Fact]
    public async Task List_ShowsSharedByNameAndCommentCount()
    {
        var review = _f.AddReview();
        await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer1, CollabFixture.Employee);
        await _f.Comments.AddCustomerCommentAsync(review.Id, CollabFixture.Customer1, null, "Mine");
        await _f.Comments.AddEmployeeReplyAsync(review.Id, CollabFixture.Employee, null, "Reply");

        var item = Assert.Single(await _f.Portal.ListAsync(CollabFixture.Customer1));

        Assert.Equal("Erin Employee", item.SharedByName);
        Assert.Equal(2, item.CommentCount);
    }

    [Fact]
    public async Task GetReview_WithoutShare_ReturnsNullAndWritesNoAuditRow()
    {
        var review = _f.AddReview();

        var model = await _f.Portal.GetReviewAsync(review.Id, CollabFixture.Customer1);

        Assert.Null(model);
        Assert.Empty(await _f.NewContext().AuditLogs.ToListAsync());
    }

    [Fact]
    public async Task GetReview_AnotherCustomersShare_ReturnsNull()
    {
        var review = _f.AddReview();
        await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer1, CollabFixture.Employee);

        Assert.Null(await _f.Portal.GetReviewAsync(review.Id, CollabFixture.Customer2));
    }

    [Fact]
    public async Task GetReview_ReturnsFindingsNoticesAndEmployeeComments()
    {
        var review = _f.AddReview(notices: 2);
        var links = await _f.Context.ReviewNotices.Where(rn => rn.ReviewId == review.Id).OrderBy(rn => rn.NoticeId).ToListAsync();
        links[0].Relevance = RelevanceRating.Low;
        links[1].Relevance = RelevanceRating.High;
        links[1].EmployeeComment = "Act now";
        await _f.Context.SaveChangesAsync();
        await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer1, CollabFixture.Employee);

        var model = await _f.Portal.GetReviewAsync(review.Id, CollabFixture.Customer1);

        Assert.NotNull(model);
        Assert.Equal("Findings text", model!.Findings);
        Assert.Equal(2, model.Notices.Count);
        Assert.Equal(RelevanceRating.High, model.Notices[0].Relevance);
        Assert.Equal("Act now", model.Notices[0].EmployeeComment);
        Assert.Equal(2, model.NoticeOptions.Count);
    }

    [Fact]
    public async Task GetReview_ShowsOwnAndEmployeeCommentsButNotOtherCustomers()
    {
        var review = _f.AddReview();
        await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer1, CollabFixture.Employee);
        await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer2, CollabFixture.Employee);
        await _f.Comments.AddCustomerCommentAsync(review.Id, CollabFixture.Customer1, null, "From one");
        await _f.Comments.AddCustomerCommentAsync(review.Id, CollabFixture.Customer2, null, "From two");
        await _f.Comments.AddEmployeeReplyAsync(review.Id, CollabFixture.Employee, null, "From staff");

        var model = await _f.Portal.GetReviewAsync(review.Id, CollabFixture.Customer1);

        Assert.Equal(new[] { "From one", "From staff" }, model!.Comments.Select(c => c.Text).OrderBy(t => t));
        Assert.Contains(model.Comments, c => c.IsMine && c.AuthorRole == Roles.Customer);
    }

    [Fact]
    public async Task GetReview_ListsCommentsInTimeOrder()
    {
        var review = _f.AddReview();
        await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer1, CollabFixture.Employee);
        await _f.Comments.AddCustomerCommentAsync(review.Id, CollabFixture.Customer1, null, "first");
        _f.Clock.Advance(TimeSpan.FromMinutes(5));
        await _f.Comments.AddEmployeeReplyAsync(review.Id, CollabFixture.Employee, null, "second");
        _f.Clock.Advance(TimeSpan.FromMinutes(5));
        await _f.Comments.AddCustomerCommentAsync(review.Id, CollabFixture.Customer1, null, "third");

        var model = await _f.Portal.GetReviewAsync(review.Id, CollabFixture.Customer1);

        Assert.Equal(new[] { "first", "second", "third" }, model!.Comments.Select(c => c.Text));
    }

    [Fact]
    public async Task GetReview_WritesAViewAuditEntry()
    {
        var review = _f.AddReview();
        await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer1, CollabFixture.Employee);

        await _f.Portal.GetReviewAsync(review.Id, CollabFixture.Customer1);

        var entry = await _f.NewContext().AuditLogs.SingleAsync(a => a.Action == AuditActions.ReviewViewed);
        Assert.Equal(CollabFixture.Customer1, entry.UserId);
        Assert.Equal(review.Id, entry.ReviewId);
    }
}
