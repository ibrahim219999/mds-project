using Hms.Web.Auth;
using Hms.Web.Models.ViewModels.Collab;
using Hms.Web.Services.Collab;
using Microsoft.EntityFrameworkCore;

namespace Hms.Tests.Collab;

public class CommentServiceTests : IDisposable
{
    private readonly CollabFixture _f = new();

    public void Dispose() => _f.Dispose();

    private async Task<int> SharedReviewAsync(int notices = 1)
    {
        var review = _f.AddReview(notices: notices);
        await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer1, CollabFixture.Employee);
        return review.Id;
    }

    [Fact]
    public async Task CustomerComment_Valid_IsSavedWithCustomerRoleAndUnread()
    {
        var reviewId = await SharedReviewAsync();

        var result = await _f.Comments.AddCustomerCommentAsync(reviewId, CollabFixture.Customer1, null, "Looks serious.");

        Assert.True(result.Succeeded);
        var saved = await _f.NewContext().Comments.SingleAsync();
        Assert.Equal(Roles.Customer, saved.AuthorRole);
        Assert.Equal(CollabFixture.Customer1, saved.AuthorId);
        Assert.False(saved.IsRead);
        Assert.Equal(_f.Clock.GetUtcNow().UtcDateTime, saved.CreatedAt);
        Assert.Null(saved.NoticeId);
    }

    [Fact]
    public async Task CustomerComment_TextIsTrimmed()
    {
        var reviewId = await SharedReviewAsync();

        await _f.Comments.AddCustomerCommentAsync(reviewId, CollabFixture.Customer1, null, "  hello  \r\n");

        Assert.Equal("hello", (await _f.NewContext().Comments.SingleAsync()).Text);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   \t \r\n ")]
    public async Task CustomerComment_EmptyOrWhitespace_IsInvalid(string? text)
    {
        var reviewId = await SharedReviewAsync();

        var result = await _f.Comments.AddCustomerCommentAsync(reviewId, CollabFixture.Customer1, null, text);

        Assert.Equal(CommentOutcome.Invalid, result.Outcome);
        Assert.Empty(await _f.NewContext().Comments.ToListAsync());
    }

    [Fact]
    public async Task CustomerComment_ExactlyMaxLength_IsAccepted()
    {
        var reviewId = await SharedReviewAsync();

        var result = await _f.Comments.AddCustomerCommentAsync(reviewId, CollabFixture.Customer1, null, new string('a', CommentRules.MaxLength));

        Assert.True(result.Succeeded);
    }

    [Fact]
    public async Task CustomerComment_OverMaxLength_IsInvalid()
    {
        var reviewId = await SharedReviewAsync();

        var result = await _f.Comments.AddCustomerCommentAsync(reviewId, CollabFixture.Customer1, null, new string('a', CommentRules.MaxLength + 1));

        Assert.Equal(CommentOutcome.Invalid, result.Outcome);
        Assert.NotNull(result.Error);
        Assert.Empty(await _f.NewContext().Comments.ToListAsync());
    }

    [Fact]
    public async Task CustomerComment_OnNoticeInReview_StoresNoticeId()
    {
        var reviewId = await SharedReviewAsync(notices: 2);
        var noticeId = (await _f.NewContext().ReviewNotices.FirstAsync()).NoticeId;

        var result = await _f.Comments.AddCustomerCommentAsync(reviewId, CollabFixture.Customer1, noticeId, "About this one");

        Assert.True(result.Succeeded);
        Assert.Equal(noticeId, (await _f.NewContext().Comments.SingleAsync()).NoticeId);
    }

    [Fact]
    public async Task CustomerComment_OnNoticeNotInReview_IsRejected()
    {
        var reviewId = await SharedReviewAsync(notices: 1);
        var otherReview = _f.AddReview("Other", notices: 1);
        var foreignNoticeId = (await _f.NewContext().ReviewNotices.FirstAsync(rn => rn.ReviewId == otherReview.Id)).NoticeId;

        var result = await _f.Comments.AddCustomerCommentAsync(reviewId, CollabFixture.Customer1, foreignNoticeId, "Sneaky");

        Assert.Equal(CommentOutcome.Invalid, result.Outcome);
        Assert.Empty(await _f.NewContext().Comments.ToListAsync());
    }

    [Fact]
    public async Task CustomerComment_WithoutShare_ReturnsNotFound()
    {
        var review = _f.AddReview();

        var result = await _f.Comments.AddCustomerCommentAsync(review.Id, CollabFixture.Customer2, null, "Hello");

        Assert.Equal(CommentOutcome.NotFound, result.Outcome);
        Assert.Empty(await _f.NewContext().Comments.ToListAsync());
    }

    [Fact]
    public async Task CustomerComment_AfterRevoke_ReturnsNotFound()
    {
        var reviewId = await SharedReviewAsync();
        await _f.Shares.RevokeAsync(reviewId, _f.Context.Shares.Single().Id, CollabFixture.Employee);

        var result = await _f.Comments.AddCustomerCommentAsync(reviewId, CollabFixture.Customer1, null, "Too late");

        Assert.Equal(CommentOutcome.NotFound, result.Outcome);
    }

    [Fact]
    public async Task CustomerComment_ScriptText_IsStoredVerbatimForLaterEncoding()
    {
        var reviewId = await SharedReviewAsync();

        await _f.Comments.AddCustomerCommentAsync(reviewId, CollabFixture.Customer1, null, "<script>alert(1)</script>");

        Assert.Equal("<script>alert(1)</script>", (await _f.NewContext().Comments.SingleAsync()).Text);
    }

    [Fact]
    public async Task EmployeeReply_Valid_IsSavedWithEmployeeRoleAndAlreadyRead()
    {
        var reviewId = await SharedReviewAsync();

        var result = await _f.Comments.AddEmployeeReplyAsync(reviewId, CollabFixture.Employee, null, "Thanks for the note.");

        Assert.True(result.Succeeded);
        var saved = await _f.NewContext().Comments.SingleAsync();
        Assert.Equal(Roles.Employee, saved.AuthorRole);
        Assert.True(saved.IsRead);
    }

    [Fact]
    public async Task EmployeeReply_ByNonOwner_ReturnsNotFound()
    {
        var reviewId = await SharedReviewAsync();

        var result = await _f.Comments.AddEmployeeReplyAsync(reviewId, CollabFixture.OtherEmployee, null, "Not mine");

        Assert.Equal(CommentOutcome.NotFound, result.Outcome);
    }

    [Fact]
    public async Task Comments_AreWrittenToTheAuditLog()
    {
        var reviewId = await SharedReviewAsync();

        await _f.Comments.AddCustomerCommentAsync(reviewId, CollabFixture.Customer1, null, "One");
        await _f.Comments.AddEmployeeReplyAsync(reviewId, CollabFixture.Employee, null, "Two");

        var actions = await _f.NewContext().AuditLogs.Select(a => a.Action).ToListAsync();
        Assert.Contains(AuditActions.CommentAdded, actions);
        Assert.Contains(AuditActions.ReplyAdded, actions);
    }

    [Fact]
    public async Task CountUnread_CountsOnlyCustomerCommentsOnOwnReviews()
    {
        var mine = await SharedReviewAsync();
        await _f.Comments.AddCustomerCommentAsync(mine, CollabFixture.Customer1, null, "One");
        await _f.Comments.AddCustomerCommentAsync(mine, CollabFixture.Customer1, null, "Two");
        await _f.Comments.AddEmployeeReplyAsync(mine, CollabFixture.Employee, null, "Reply");
        var theirs = _f.AddReview("Theirs", CollabFixture.OtherEmployee);
        await _f.Shares.ShareAsync(theirs.Id, CollabFixture.Customer1, CollabFixture.OtherEmployee);
        await _f.Comments.AddCustomerCommentAsync(theirs.Id, CollabFixture.Customer1, null, "Elsewhere");

        Assert.Equal(2, await _f.Comments.CountUnreadAsync(CollabFixture.Employee));
        Assert.Equal(1, await _f.Comments.CountUnreadAsync(CollabFixture.OtherEmployee));
    }

    [Fact]
    public async Task MarkRead_WithoutCommentId_MarksEveryUnreadCommentOfTheReview()
    {
        var reviewId = await SharedReviewAsync();
        await _f.Comments.AddCustomerCommentAsync(reviewId, CollabFixture.Customer1, null, "One");
        await _f.Comments.AddCustomerCommentAsync(reviewId, CollabFixture.Customer1, null, "Two");

        var marked = await _f.Comments.MarkReadAsync(reviewId, CollabFixture.Employee, null);

        Assert.Equal(2, marked);
        Assert.Equal(0, await _f.Comments.CountUnreadAsync(CollabFixture.Employee));
    }

    [Fact]
    public async Task MarkRead_WithCommentId_MarksOnlyThatComment()
    {
        var reviewId = await SharedReviewAsync();
        await _f.Comments.AddCustomerCommentAsync(reviewId, CollabFixture.Customer1, null, "One");
        await _f.Comments.AddCustomerCommentAsync(reviewId, CollabFixture.Customer1, null, "Two");
        var firstId = (await _f.NewContext().Comments.OrderBy(c => c.Id).FirstAsync()).Id;

        var marked = await _f.Comments.MarkReadAsync(reviewId, CollabFixture.Employee, firstId);

        Assert.Equal(1, marked);
        Assert.Equal(1, await _f.Comments.CountUnreadAsync(CollabFixture.Employee));
    }

    [Fact]
    public async Task MarkRead_ByNonOwner_ReturnsNullAndChangesNothing()
    {
        var reviewId = await SharedReviewAsync();
        await _f.Comments.AddCustomerCommentAsync(reviewId, CollabFixture.Customer1, null, "One");

        var marked = await _f.Comments.MarkReadAsync(reviewId, CollabFixture.OtherEmployee, null);

        Assert.Null(marked);
        Assert.Equal(1, await _f.Comments.CountUnreadAsync(CollabFixture.Employee));
    }
}
