using Hms.Tests.Helpers;
using Hms.Web.Models.Enums;
using Hms.Web.Models.ViewModels.Research;
using Hms.Web.Services.Research;
using Microsoft.EntityFrameworkCore;

namespace Hms.Tests.Research;

/// <summary>Keyword search, filters, sorting and paging (user stories US1 and US2).</summary>
public class SearchServiceTests
{
    private static SearchService MakeService(TestDb db) => new(db.Context);

    private static async Task<List<string>> NumbersAsync(SearchService service, SearchCriteria criteria, int pageSize = 20)
    {
        var result = await service.SearchAsync(criteria, pageSize);
        return result.Items.Select(i => i.RecallNumber).ToList();
    }

    [Fact]
    public async Task Search_EmptyQuery_ReturnsEveryNotice()
    {
        using var db = new TestDb();
        ResearchTestData.SeedStandardSet(db.Context);

        var result = await MakeService(db).SearchAsync(new SearchCriteria());

        Assert.Equal(5, result.TotalCount);
        Assert.Equal(5, result.Items.Count);
    }

    [Fact]
    public async Task Search_SingleTerm_MatchesTradeName()
    {
        using var db = new TestDb();
        ResearchTestData.SeedStandardSet(db.Context);

        var numbers = await NumbersAsync(MakeService(db), new SearchCriteria { Q = "ventilator" });

        Assert.Equal(new[] { "Z-0005-2022" }, numbers);
    }

    [Fact]
    public async Task Search_IsCaseInsensitive()
    {
        using var db = new TestDb();
        ResearchTestData.SeedStandardSet(db.Context);
        var service = MakeService(db);

        var lower = await NumbersAsync(service, new SearchCriteria { Q = "alpha corp" });
        var upper = await NumbersAsync(service, new SearchCriteria { Q = "ALPHA CORP" });

        Assert.Equal(2, lower.Count);
        Assert.Equal(lower, upper);
    }

    [Fact]
    public async Task Search_MultipleTerms_MustAllMatch()
    {
        using var db = new TestDb();
        ResearchTestData.SeedStandardSet(db.Context);
        var service = MakeService(db);

        var both = await NumbersAsync(service, new SearchCriteria { Q = "tracheal cannula" });
        var neither = await NumbersAsync(service, new SearchCriteria { Q = "tracheal ventilator" });

        Assert.Equal(new[] { "Z-0004-2021" }, both);
        Assert.Empty(neither);
    }

    [Theory]
    [InlineData("Z-0003-2021", "Z-0003-2021")]
    [InlineData("Gamma", "Z-0003-2021")]
    [InlineData("mislabelled", "Z-0003-2021")]
    [InlineData("Wrong label", "Z-0003-2021")]
    [InlineData("VALVE SIZER", "Z-0003-2021")]
    public async Task Search_MatchesEverySearchableField(string query, string expected)
    {
        using var db = new TestDb();
        ResearchTestData.SeedStandardSet(db.Context);

        var numbers = await NumbersAsync(MakeService(db), new SearchCriteria { Q = query });

        Assert.Equal(new[] { expected }, numbers);
    }

    [Fact]
    public async Task Search_NoMatch_ReturnsEmptyResult()
    {
        using var db = new TestDb();
        ResearchTestData.SeedStandardSet(db.Context);

        var result = await MakeService(db).SearchAsync(new SearchCriteria { Q = "zzzzz" });

        Assert.Equal(0, result.TotalCount);
        Assert.Empty(result.Items);
        Assert.Equal(1, result.TotalPages);
    }

    [Theory]
    [InlineData("%")]
    [InlineData("_")]
    [InlineData("100%")]
    public async Task Search_LikeWildcardsTypedByUser_AreMatchedLiterally(string query)
    {
        using var db = new TestDb();
        ResearchTestData.SeedStandardSet(db.Context);

        var result = await MakeService(db).SearchAsync(new SearchCriteria { Q = query });

        Assert.Equal(0, result.TotalCount);
    }

    [Fact]
    public async Task Search_SqlInjectionText_IsTreatedAsPlainText()
    {
        using var db = new TestDb();
        ResearchTestData.SeedStandardSet(db.Context);

        var result = await MakeService(db).SearchAsync(new SearchCriteria { Q = "'; DROP TABLE Notices; --" });

        Assert.Equal(0, result.TotalCount);
        Assert.Equal(5, await db.Context.Notices.CountAsync());
    }

    [Fact]
    public async Task Search_FilterByRecallClass()
    {
        using var db = new TestDb();
        ResearchTestData.SeedStandardSet(db.Context);

        var numbers = await NumbersAsync(MakeService(db), new SearchCriteria { RecallClass = RecallClass.ClassI, Sort = SearchSort.Oldest });

        Assert.Equal(new[] { "Z-0001-2020", "Z-0004-2021" }, numbers);
    }

    [Fact]
    public async Task Search_FilterByProductCode_AndFirm()
    {
        using var db = new TestDb();
        ResearchTestData.SeedStandardSet(db.Context);
        var service = MakeService(db);

        var byCode = await NumbersAsync(service, new SearchCriteria { ProductCode = "bsk" });
        var byFirm = await NumbersAsync(service, new SearchCriteria { Firm = "beta" });

        Assert.Equal(2, byCode.Count);
        Assert.Equal(new[] { "Z-0002-2020" }, byFirm);
    }

    [Fact]
    public async Task Search_PostedDateRange_IncludesBothEndDates()
    {
        using var db = new TestDb();
        ResearchTestData.SeedStandardSet(db.Context);

        var numbers = await NumbersAsync(MakeService(db), new SearchCriteria
        {
            PostedFrom = new DateTime(2020, 3, 5),
            PostedTo = new DateTime(2021, 2, 14),
            Sort = SearchSort.Oldest
        });

        Assert.Equal(new[] { "Z-0002-2020", "Z-0004-2021" }, numbers);
    }

    [Fact]
    public async Task Search_OngoingAndTerminatedFilters_SplitTheData()
    {
        using var db = new TestDb();
        ResearchTestData.SeedStandardSet(db.Context);
        var service = MakeService(db);

        var ongoing = await service.SearchAsync(new SearchCriteria { Status = StatusFilter.Ongoing });
        var terminated = await service.SearchAsync(new SearchCriteria { Status = StatusFilter.Terminated });

        Assert.Equal(3, ongoing.TotalCount);
        Assert.Equal(2, terminated.TotalCount);
        Assert.All(terminated.Items, i => Assert.False(i.IsOngoing));
    }

    [Fact]
    public async Task Search_KeywordAndFiltersCombine()
    {
        using var db = new TestDb();
        ResearchTestData.SeedStandardSet(db.Context);

        var numbers = await NumbersAsync(MakeService(db), new SearchCriteria { Q = "tube", RecallClass = RecallClass.ClassI, Status = StatusFilter.Ongoing });

        Assert.Equal(new[] { "Z-0001-2020" }, numbers);
    }

    [Theory]
    [InlineData(SearchSort.Newest, "Z-0005-2022", "Z-0001-2020")]
    [InlineData(SearchSort.Oldest, "Z-0001-2020", "Z-0005-2022")]
    [InlineData(SearchSort.MostSerious, "Z-0004-2021", "Z-0003-2021")]
    [InlineData(SearchSort.Firm, "Z-0001-2020", "Z-0003-2021")]
    public async Task Search_Sorting_OrdersAsRequested(SearchSort sort, string first, string last)
    {
        using var db = new TestDb();
        ResearchTestData.SeedStandardSet(db.Context);

        var numbers = await NumbersAsync(MakeService(db), new SearchCriteria { Sort = sort });

        Assert.Equal(first, numbers.First());
        Assert.Equal(last, numbers.Last());
    }

    [Fact]
    public async Task Search_Paging_SplitsResultsAndReportsTotals()
    {
        using var db = new TestDb();
        ResearchTestData.SeedStandardSet(db.Context);
        var service = MakeService(db);

        var second = await service.SearchAsync(new SearchCriteria { Page = 2, Sort = SearchSort.Oldest }, pageSize: 2);

        Assert.Equal(2, second.Items.Count);
        Assert.Equal(3, second.TotalPages);
        Assert.Equal(5, second.TotalCount);
        Assert.True(second.HasPrevious);
        Assert.True(second.HasNext);
        Assert.Equal(3, second.FirstItemNumber);
        Assert.Equal(4, second.LastItemNumber);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(-5, 1)]
    [InlineData(3, 3)]
    [InlineData(99, 3)]
    public async Task Search_PageOutOfRange_IsClampedToValidPage(int requested, int expectedPage)
    {
        using var db = new TestDb();
        ResearchTestData.SeedStandardSet(db.Context);

        var result = await MakeService(db).SearchAsync(new SearchCriteria { Page = requested }, pageSize: 2);

        Assert.Equal(expectedPage, result.Page);
        Assert.NotEmpty(result.Items);
    }

    [Fact]
    public async Task GetProductCodes_ReturnsDistinctCodesWithNames()
    {
        using var db = new TestDb();
        ResearchTestData.SeedStandardSet(db.Context);

        var codes = await MakeService(db).GetProductCodesAsync();

        Assert.Equal(new[] { "BSK", "BSZ", "BTL", "DRO" }, codes.Select(c => c.Code));
        Assert.Equal("CUFF, TRACHEAL TUBE", codes.First(c => c.Code == "BSK").Name);
    }

    [Fact]
    public void SearchCriteria_PostedFromAfterPostedTo_FailsValidation()
    {
        var criteria = new SearchCriteria { PostedFrom = new DateTime(2022, 1, 1), PostedTo = new DateTime(2021, 1, 1) };

        var errors = criteria.Validate(new System.ComponentModel.DataAnnotations.ValidationContext(criteria)).ToList();

        Assert.Single(errors);
    }

    [Fact]
    public void SearchCriteria_ToRouteValues_OmitsDefaultsAndKeepsSetValues()
    {
        var criteria = new SearchCriteria { Q = " valve ", RecallClass = RecallClass.ClassI, Smart = true };

        var values = criteria.ToRouteValues(page: 3);

        Assert.Equal("valve", values["q"]);
        Assert.Equal("1", values["recallClass"]);
        Assert.Equal("true", values["smart"]);
        Assert.Equal("3", values["page"]);
        Assert.False(values.ContainsKey("status"));
        Assert.False(values.ContainsKey("sort"));
        Assert.False(criteria.ToRouteValues(1).ContainsKey("page"));
    }
}
