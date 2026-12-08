using Hms.Web.Models.Enums;
using Hms.Web.Services.Collab;
using Microsoft.EntityFrameworkCore;

namespace Hms.Tests.Collab;

public class FeedbackAndReportTests : IDisposable
{
    private readonly CollabFixture _f = new();

    public void Dispose() => _f.Dispose();

    [Fact]
    public async Task Overview_ListsOnlyOwnSharedOrCommentedReviewsWithUnreadCounts()
    {
        var shared = _f.AddReview("Shared");
        _f.AddReview("Private");
        var foreign = _f.AddReview("Foreign", CollabFixture.OtherEmployee);
        await _f.Shares.ShareAsync(shared.Id, CollabFixture.Customer1, CollabFixture.Employee);
        await _f.Shares.ShareAsync(foreign.Id, CollabFixture.Customer1, CollabFixture.OtherEmployee);
        await _f.Comments.AddCustomerCommentAsync(shared.Id, CollabFixture.Customer1, null, "Hello");

        var overview = await _f.Feedback.GetOverviewAsync(CollabFixture.Employee);

        var item = Assert.Single(overview);
        Assert.Equal("Shared", item.Title);
        Assert.Equal(1, item.UnreadCount);
        Assert.Equal(1, item.ActiveShares);
    }

    [Fact]
    public async Task ReviewFeedback_IncludesCommentsFromBothCustomersAndEmployee()
    {
        var review = _f.AddReview();
        await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer1, CollabFixture.Employee);
        await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer2, CollabFixture.Employee);
        await _f.Comments.AddCustomerCommentAsync(review.Id, CollabFixture.Customer1, null, "A");
        await _f.Comments.AddCustomerCommentAsync(review.Id, CollabFixture.Customer2, null, "B");
        await _f.Comments.AddEmployeeReplyAsync(review.Id, CollabFixture.Employee, null, "C");

        var model = await _f.Feedback.GetReviewAsync(review.Id, CollabFixture.Employee);

        Assert.Equal(3, model!.Comments.Count);
        Assert.Equal(2, model.UnreadCount);
        Assert.Equal(2, model.SharedWith.Count);
    }

    [Fact]
    public async Task ReviewFeedback_ForNonOwner_ReturnsNull()
    {
        var review = _f.AddReview();

        Assert.Null(await _f.Feedback.GetReviewAsync(review.Id, CollabFixture.OtherEmployee));
    }

    [Fact]
    public async Task Report_CountsNoticesPerRelevance()
    {
        var review = _f.AddReview(notices: 5);
        var ratings = new[] { RelevanceRating.High, RelevanceRating.High, RelevanceRating.Medium, RelevanceRating.Low, RelevanceRating.NotRated };
        var links = await _f.Context.ReviewNotices.Where(rn => rn.ReviewId == review.Id).OrderBy(rn => rn.NoticeId).ToListAsync();
        for (var i = 0; i < links.Count; i++)
        {
            links[i].Relevance = ratings[i];
        }

        await _f.Context.SaveChangesAsync();

        var report = await _f.Reports.BuildAsync(review.Id, CollabFixture.Employee);

        Assert.NotNull(report);
        Assert.Equal(5, report!.TotalNotices);
        Assert.Equal(2, report.HighCount);
        Assert.Equal(1, report.MediumCount);
        Assert.Equal(1, report.LowCount);
        Assert.Equal(1, report.NotRatedCount);
        Assert.Equal(RelevanceRating.High, report.Notices[0].Relevance);
        Assert.Equal(_f.Clock.GetUtcNow().UtcDateTime, report.GeneratedAt);
        Assert.Equal("Erin Employee", report.PreparedBy);
    }

    [Fact]
    public async Task Report_SharedWithListsOnlyActiveCustomers()
    {
        var review = _f.AddReview();
        await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer1, CollabFixture.Employee);
        await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer2, CollabFixture.Employee);
        var second = _f.Context.Shares.First(s => s.CustomerId == CollabFixture.Customer2);
        await _f.Shares.RevokeAsync(review.Id, second.Id, CollabFixture.Employee);

        var report = await _f.Reports.BuildAsync(review.Id, CollabFixture.Employee);

        var name = Assert.Single(report!.SharedWith);
        Assert.Contains("Chris Customer", name);
    }

    [Fact]
    public async Task Report_ForNonOwner_ReturnsNull()
    {
        var review = _f.AddReview();

        Assert.Null(await _f.Reports.BuildAsync(review.Id, CollabFixture.OtherEmployee));
        Assert.Null(await _f.Reports.GeneratePdfAsync(review.Id, CollabFixture.OtherEmployee));
    }

    [Fact]
    public async Task GeneratePdf_ReturnsPdfBytesAndAuditsTheDownload()
    {
        var review = _f.AddReview(notices: 2);

        var pdf = await _f.Reports.GeneratePdfAsync(review.Id, CollabFixture.Employee);

        Assert.NotNull(pdf);
        Assert.Equal("%PDF", System.Text.Encoding.ASCII.GetString(pdf!.Content, 0, 4));
        Assert.EndsWith(".pdf", pdf.FileName);
        Assert.Equal(1, await _f.NewContext().AuditLogs.CountAsync(a => a.Action == AuditActions.ReportGenerated));
    }
}
