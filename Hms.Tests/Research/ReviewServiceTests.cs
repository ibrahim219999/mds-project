using Hms.Tests.Helpers;
using Hms.Web.Models.Enums;
using Hms.Web.Models.ViewModels.Research;
using Hms.Web.Services.Research;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace Hms.Tests.Research;

/// <summary>Risk review rules (user stories US4 and US5).</summary>
public class ReviewServiceTests
{
    private const string Owner = ResearchTestData.Owner;
    private const string Other = ResearchTestData.OtherUser;

    private static ReviewService MakeService(TestDb db) => new(db.Context, NullLogger<ReviewService>.Instance);

    private static async Task<int> CreateReviewAsync(ReviewService service, string owner = Owner, string title = "My review")
    {
        var result = await service.CreateAsync(owner, new ReviewInput { Title = title });
        return result.Id!.Value;
    }

    [Fact]
    public async Task Create_ValidInput_StoresTrimmedDraftOwnedByEmployee()
    {
        using var db = new TestDb();
        ResearchTestData.SeedStandardSet(db.Context);

        var result = await MakeService(db).CreateAsync(Owner, new ReviewInput { Title = "  Cuff review  ", DeviceUnderReview = " Tube " });

        Assert.True(result.Succeeded);
        var review = await db.NewContext().RiskReviews.SingleAsync();
        Assert.Equal("Cuff review", review.Title);
        Assert.Equal("Tube", review.DeviceUnderReview);
        Assert.Equal(ReviewStatus.Draft, review.Status);
        Assert.Equal(Owner, review.CreatedById);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Create_EmptyTitle_IsRejected(string title)
    {
        using var db = new TestDb();
        ResearchTestData.SeedStandardSet(db.Context);

        var result = await MakeService(db).CreateAsync(Owner, new ReviewInput { Title = title });

        Assert.Equal(OperationStatus.Invalid, result.Status);
        Assert.Empty(db.Context.RiskReviews);
    }

    [Fact]
    public async Task Create_TitleOver200Characters_IsRejected()
    {
        using var db = new TestDb();
        ResearchTestData.SeedStandardSet(db.Context);

        var result = await MakeService(db).CreateAsync(Owner, new ReviewInput { Title = new string('a', 201) });

        Assert.Equal(OperationStatus.Invalid, result.Status);
    }

    [Fact]
    public async Task Update_ChangesFields_AndRefreshesUpdatedAt()
    {
        using var db = new TestDb();
        ResearchTestData.SeedStandardSet(db.Context);
        var service = MakeService(db);
        var id = await CreateReviewAsync(service);
        var review = await db.Context.RiskReviews.SingleAsync();
        review.UpdatedAt = new DateTime(2020, 1, 1);
        await db.Context.SaveChangesAsync();

        var result = await service.UpdateAsync(id, Owner, new ReviewInput { Title = "Renamed", Description = "New text" });

        Assert.True(result.Succeeded);
        var saved = await db.NewContext().RiskReviews.SingleAsync();
        Assert.Equal("Renamed", saved.Title);
        Assert.True(saved.UpdatedAt > new DateTime(2020, 1, 1));
    }

    [Fact]
    public async Task OtherEmployee_CannotSeeEditOrDeleteAReview()
    {
        using var db = new TestDb();
        ResearchTestData.SeedStandardSet(db.Context);
        var service = MakeService(db);
        var id = await CreateReviewAsync(service);

        Assert.Null(await service.GetDetailsAsync(id, Other));
        Assert.Null(await service.GetInputAsync(id, Other));
        Assert.Equal(OperationStatus.NotFound, (await service.UpdateAsync(id, Other, new ReviewInput { Title = "Hack" })).Status);
        Assert.Equal(OperationStatus.NotFound, (await service.DeleteAsync(id, Other)).Status);
        Assert.Equal(OperationStatus.NotFound, (await service.SaveFindingsAsync(id, Other, "x")).Status);
        Assert.Equal(OperationStatus.NotFound, (await service.SetStatusAsync(id, Other, ReviewStatus.Closed)).Status);
        Assert.Equal("My review", (await db.NewContext().RiskReviews.SingleAsync()).Title);
    }

    [Fact]
    public async Task OtherEmployee_CannotAddRemoveOrRateNotices()
    {
        using var db = new TestDb();
        var notices = ResearchTestData.SeedStandardSet(db.Context);
        var service = MakeService(db);
        var id = await CreateReviewAsync(service);
        await service.AddNoticesAsync(id, Owner, new[] { notices[0].Id });

        Assert.Equal(OperationStatus.NotFound, (await service.AddNoticesAsync(id, Other, new[] { notices[1].Id })).Status);
        Assert.Equal(OperationStatus.NotFound, (await service.RemoveNoticeAsync(id, Other, notices[0].Id)).Status);
        var update = await service.UpdateNoticeAsync(id, Other, notices[0].Id, new ReviewNoticeInput { Relevance = RelevanceRating.High });
        Assert.Equal(OperationStatus.NotFound, update.Status);
        Assert.Equal(1, await db.NewContext().ReviewNotices.CountAsync());
    }

    [Fact]
    public async Task List_ShowsOnlyOwnReviews_WithCounts()
    {
        using var db = new TestDb();
        var notices = ResearchTestData.SeedStandardSet(db.Context);
        var service = MakeService(db);
        var mine = await CreateReviewAsync(service, Owner, "Mine");
        await CreateReviewAsync(service, Other, "Theirs");
        await service.AddNoticesAsync(mine, Owner, notices.Take(2).Select(n => n.Id));
        await service.UpdateNoticeAsync(mine, Owner, notices[0].Id, new ReviewNoticeInput { Relevance = RelevanceRating.High });

        var list = await service.ListAsync(Owner);

        var item = Assert.Single(list);
        Assert.Equal("Mine", item.Title);
        Assert.Equal(2, item.NoticeCount);
        Assert.Equal(1, item.HighCount);
    }

    [Fact]
    public async Task AddNotices_SameNoticeTwice_IsRejectedAsDuplicate()
    {
        using var db = new TestDb();
        var notices = ResearchTestData.SeedStandardSet(db.Context);
        var service = MakeService(db);
        var id = await CreateReviewAsync(service);

        var first = await service.AddNoticesAsync(id, Owner, new[] { notices[0].Id });
        var second = await service.AddNoticesAsync(id, Owner, new[] { notices[0].Id });

        Assert.True(first.Succeeded);
        Assert.Equal(OperationStatus.Duplicate, second.Status);
        Assert.Equal(1, await db.NewContext().ReviewNotices.CountAsync());
    }

    [Fact]
    public async Task AddNotices_MixOfNewAndExisting_AddsOnlyNewOnes()
    {
        using var db = new TestDb();
        var notices = ResearchTestData.SeedStandardSet(db.Context);
        var service = MakeService(db);
        var id = await CreateReviewAsync(service);
        await service.AddNoticesAsync(id, Owner, new[] { notices[0].Id });

        var result = await service.AddNoticesAsync(id, Owner, new[] { notices[0].Id, notices[1].Id, notices[1].Id });

        Assert.True(result.Succeeded);
        Assert.Contains("Added 1 notice", result.Message);
        Assert.Equal(2, await db.NewContext().ReviewNotices.CountAsync());
    }

    [Fact]
    public async Task AddNotices_NothingSelected_OrUnknownIds_AreInvalid()
    {
        using var db = new TestDb();
        ResearchTestData.SeedStandardSet(db.Context);
        var service = MakeService(db);
        var id = await CreateReviewAsync(service);

        var empty = await service.AddNoticesAsync(id, Owner, Array.Empty<int>());
        var unknown = await service.AddNoticesAsync(id, Owner, new[] { 99999 });

        Assert.Equal(OperationStatus.Invalid, empty.Status);
        Assert.Equal(OperationStatus.Invalid, unknown.Status);
    }

    [Fact]
    public async Task RemoveNotice_DeletesOnlyTheLink_AndUnknownNoticeIsNotFound()
    {
        using var db = new TestDb();
        var notices = ResearchTestData.SeedStandardSet(db.Context);
        var service = MakeService(db);
        var id = await CreateReviewAsync(service);
        await service.AddNoticesAsync(id, Owner, new[] { notices[0].Id });

        var removed = await service.RemoveNoticeAsync(id, Owner, notices[0].Id);
        var again = await service.RemoveNoticeAsync(id, Owner, notices[0].Id);

        Assert.True(removed.Succeeded);
        Assert.Equal(OperationStatus.NotFound, again.Status);
        Assert.Empty(db.NewContext().ReviewNotices);
        Assert.Equal(5, await db.NewContext().Notices.CountAsync());
    }

    [Fact]
    public async Task UpdateNotice_StoresRatingAndComment()
    {
        using var db = new TestDb();
        var notices = ResearchTestData.SeedStandardSet(db.Context);
        var service = MakeService(db);
        var id = await CreateReviewAsync(service);
        await service.AddNoticesAsync(id, Owner, new[] { notices[0].Id });

        var result = await service.UpdateNoticeAsync(id, Owner, notices[0].Id,
            new ReviewNoticeInput { Relevance = RelevanceRating.Medium, EmployeeComment = "  Looks relevant <b>  " });

        Assert.True(result.Succeeded);
        var link = await db.NewContext().ReviewNotices.SingleAsync();
        Assert.Equal(RelevanceRating.Medium, link.Relevance);
        Assert.Equal("Looks relevant <b>", link.EmployeeComment);
    }

    [Fact]
    public async Task UpdateNotice_CommentOver4000Characters_OrBadRating_IsRejected()
    {
        using var db = new TestDb();
        var notices = ResearchTestData.SeedStandardSet(db.Context);
        var service = MakeService(db);
        var id = await CreateReviewAsync(service);
        await service.AddNoticesAsync(id, Owner, new[] { notices[0].Id });

        var tooLong = await service.UpdateNoticeAsync(id, Owner, notices[0].Id, new ReviewNoticeInput { EmployeeComment = new string('x', 4001) });
        var badRating = await service.UpdateNoticeAsync(id, Owner, notices[0].Id, new ReviewNoticeInput { Relevance = (RelevanceRating)42 });
        var maxLength = await service.UpdateNoticeAsync(id, Owner, notices[0].Id, new ReviewNoticeInput { EmployeeComment = new string('x', 4000) });

        Assert.Equal(OperationStatus.Invalid, tooLong.Status);
        Assert.Equal(OperationStatus.Invalid, badRating.Status);
        Assert.True(maxLength.Succeeded);
    }

    [Fact]
    public async Task Details_SummarisesNoticesByRelevance()
    {
        using var db = new TestDb();
        var notices = ResearchTestData.SeedStandardSet(db.Context);
        var service = MakeService(db);
        var id = await CreateReviewAsync(service);
        await service.AddNoticesAsync(id, Owner, notices.Select(n => n.Id));
        await service.UpdateNoticeAsync(id, Owner, notices[0].Id, new ReviewNoticeInput { Relevance = RelevanceRating.High });
        await service.UpdateNoticeAsync(id, Owner, notices[1].Id, new ReviewNoticeInput { Relevance = RelevanceRating.High });
        await service.UpdateNoticeAsync(id, Owner, notices[2].Id, new ReviewNoticeInput { Relevance = RelevanceRating.Medium });
        await service.UpdateNoticeAsync(id, Owner, notices[3].Id, new ReviewNoticeInput { Relevance = RelevanceRating.Low });

        var details = await service.GetDetailsAsync(id, Owner);

        Assert.NotNull(details);
        Assert.Equal(new RelevanceSummary(2, 1, 1, 1), details.Summary);
        Assert.Equal(5, details.Summary.Total);
        Assert.Equal(RelevanceRating.High, details.Notices.First().Relevance);
    }

    [Fact]
    public async Task SaveFindings_StoresTextAndRejectsOverLimit()
    {
        using var db = new TestDb();
        ResearchTestData.SeedStandardSet(db.Context);
        var service = MakeService(db);
        var id = await CreateReviewAsync(service);

        var ok = await service.SaveFindingsAsync(id, Owner, "  Cuff seals fail.  ");
        var tooLong = await service.SaveFindingsAsync(id, Owner, new string('f', 8001));

        Assert.True(ok.Succeeded);
        Assert.Equal(OperationStatus.Invalid, tooLong.Status);
        Assert.Equal("Cuff seals fail.", (await db.NewContext().RiskReviews.SingleAsync()).Findings);
    }

    [Fact]
    public async Task SetStatus_CanCloseAndReopen_ButNeverSetsShared()
    {
        using var db = new TestDb();
        ResearchTestData.SeedStandardSet(db.Context);
        var service = MakeService(db);
        var id = await CreateReviewAsync(service);

        Assert.True((await service.SetStatusAsync(id, Owner, ReviewStatus.Closed)).Succeeded);
        Assert.True((await service.SetStatusAsync(id, Owner, ReviewStatus.Draft)).Succeeded);
        var toShared = await service.SetStatusAsync(id, Owner, ReviewStatus.Shared);

        Assert.Equal(OperationStatus.Invalid, toShared.Status);
        Assert.Equal(ReviewStatus.Draft, (await db.NewContext().RiskReviews.SingleAsync()).Status);
    }

    [Fact]
    public async Task SharedReview_KeepsItsStatus_WhenEmployeeEditsIt()
    {
        using var db = new TestDb();
        var notices = ResearchTestData.SeedStandardSet(db.Context);
        var service = MakeService(db);
        var id = await CreateReviewAsync(service);
        var review = await db.Context.RiskReviews.SingleAsync();
        review.Status = ReviewStatus.Shared;
        await db.Context.SaveChangesAsync();

        await service.UpdateAsync(id, Owner, new ReviewInput { Title = "Edited" });
        await service.AddNoticesAsync(id, Owner, new[] { notices[0].Id });
        await service.UpdateNoticeAsync(id, Owner, notices[0].Id, new ReviewNoticeInput { Relevance = RelevanceRating.High, EmployeeComment = "c" });
        await service.SaveFindingsAsync(id, Owner, "Findings");
        var downgrade = await service.SetStatusAsync(id, Owner, ReviewStatus.Draft);

        Assert.Equal(OperationStatus.Invalid, downgrade.Status);
        Assert.Equal(ReviewStatus.Shared, (await db.NewContext().RiskReviews.SingleAsync()).Status);
    }

    [Fact]
    public async Task Delete_RemovesReviewAndItsLinks_ButKeepsNotices()
    {
        using var db = new TestDb();
        var notices = ResearchTestData.SeedStandardSet(db.Context);
        var service = MakeService(db);
        var id = await CreateReviewAsync(service);
        await service.AddNoticesAsync(id, Owner, notices.Select(n => n.Id));

        var result = await service.DeleteAsync(id, Owner);

        Assert.True(result.Succeeded);
        Assert.Empty(db.NewContext().RiskReviews);
        Assert.Empty(db.NewContext().ReviewNotices);
        Assert.Equal(5, await db.NewContext().Notices.CountAsync());
    }
}
