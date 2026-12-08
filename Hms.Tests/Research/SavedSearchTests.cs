using Hms.Tests.Helpers;
using Hms.Web.Models;
using Hms.Web.Models.Enums;
using Hms.Web.Models.ViewModels.Research;
using Hms.Web.Services.Research;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace Hms.Tests.Research;

/// <summary>Saved searches: JSON round-trip, owner checks and limits (part of user story US2).</summary>
public class SavedSearchTests
{
    private const string Owner = ResearchTestData.Owner;
    private const string Other = ResearchTestData.OtherUser;

    private static SavedSearchService MakeService(TestDb db)
    {
        ResearchTestData.AddUsers(db.Context, Owner, Other);
        return new SavedSearchService(db.Context, NullLogger<SavedSearchService>.Instance);
    }

    private static SearchCriteria SampleCriteria() => new()
    {
        Q = "tracheal tube",
        RecallClass = RecallClass.ClassI,
        ProductCode = "BSK",
        Firm = "Alpha",
        PostedFrom = new DateTime(2020, 1, 1),
        PostedTo = new DateTime(2021, 12, 31),
        Status = StatusFilter.Ongoing,
        Sort = SearchSort.MostSerious,
        Smart = true,
        Page = 7
    };

    [Fact]
    public void Json_RoundTrip_PreservesCriteria_AndDropsPage()
    {
        var json = SearchCriteriaSerializer.Serialise(SampleCriteria());

        var restored = SearchCriteriaSerializer.TryDeserialise(json);

        Assert.NotNull(restored);
        Assert.Equal("tracheal tube", restored.Q);
        Assert.Equal(RecallClass.ClassI, restored.RecallClass);
        Assert.Equal("BSK", restored.ProductCode);
        Assert.Equal("Alpha", restored.Firm);
        Assert.Equal(new DateTime(2020, 1, 1), restored.PostedFrom);
        Assert.Equal(new DateTime(2021, 12, 31), restored.PostedTo);
        Assert.Equal(StatusFilter.Ongoing, restored.Status);
        Assert.Equal(SearchSort.MostSerious, restored.Sort);
        Assert.True(restored.Smart);
        Assert.Equal(1, restored.Page);
    }

    [Theory]
    [InlineData("")]
    [InlineData("not json at all")]
    [InlineData("{\"sort\":\"Sideways\"}")]
    [InlineData("{\"postedFrom\":\"2022-01-01\",\"postedTo\":\"2021-01-01\"}")]
    public void TryDeserialise_DamagedOrInvalidJson_ReturnsNull(string json) =>
        Assert.Null(SearchCriteriaSerializer.TryDeserialise(json));

    [Fact]
    public async Task Save_StoresJson_AndGetReturnsCriteria()
    {
        using var db = new TestDb();
        var service = MakeService(db);

        var result = await service.SaveAsync(Owner, "  Open class I  ", SampleCriteria());
        var run = await service.GetAsync(result.Id!.Value, Owner);

        Assert.True(result.Succeeded);
        Assert.NotNull(run);
        Assert.Equal("Open class I", run.Name);
        Assert.Equal("tracheal tube", run.Criteria!.Q);
    }

    [Fact]
    public async Task Save_BlankName_TooLongName_OrEmptyCriteria_AreRejected()
    {
        using var db = new TestDb();
        var service = MakeService(db);

        var blank = await service.SaveAsync(Owner, "  ", SampleCriteria());
        var longName = await service.SaveAsync(Owner, new string('n', 101), SampleCriteria());
        var empty = await service.SaveAsync(Owner, "Nothing", new SearchCriteria());

        Assert.Equal(OperationStatus.Invalid, blank.Status);
        Assert.Equal(OperationStatus.Invalid, longName.Status);
        Assert.Equal(OperationStatus.Invalid, empty.Status);
        Assert.Empty(db.Context.SavedSearches);
    }

    [Fact]
    public async Task Save_BeyondTheLimit_IsRejected()
    {
        using var db = new TestDb();
        var service = MakeService(db);
        for (var i = 0; i < SavedSearchService.MaxPerEmployee; i++)
        {
            await service.SaveAsync(Owner, "Search " + i, SampleCriteria());
        }

        var result = await service.SaveAsync(Owner, "One too many", SampleCriteria());

        Assert.Equal(OperationStatus.Invalid, result.Status);
    }

    [Fact]
    public async Task OtherEmployee_CannotReadOrDeleteMySavedSearch()
    {
        using var db = new TestDb();
        var service = MakeService(db);
        var id = (await service.SaveAsync(Owner, "Private", SampleCriteria())).Id!.Value;

        Assert.Null(await service.GetAsync(id, Other));
        Assert.Equal(OperationStatus.NotFound, (await service.DeleteAsync(id, Other)).Status);
        Assert.Empty(await service.ListAsync(Other));
        Assert.Single(await service.ListAsync(Owner));
    }

    [Fact]
    public async Task Delete_RemovesTheSavedSearch()
    {
        using var db = new TestDb();
        var service = MakeService(db);
        var id = (await service.SaveAsync(Owner, "Temp", SampleCriteria())).Id!.Value;

        var result = await service.DeleteAsync(id, Owner);

        Assert.True(result.Succeeded);
        Assert.Empty(await db.NewContext().SavedSearches.ToListAsync());
    }

    [Fact]
    public async Task List_MarksDamagedRowsAsUnreadable_InsteadOfThrowing()
    {
        using var db = new TestDb();
        var service = MakeService(db);
        db.Context.SavedSearches.Add(new SavedSearch { OwnerId = Owner, Name = "Broken", QueryJson = "{oops" });
        await db.Context.SaveChangesAsync();

        var item = Assert.Single(await service.ListAsync(Owner));

        Assert.False(item.IsReadable);
        Assert.Null((await service.GetAsync(item.Id, Owner))!.Criteria);
    }

    [Fact]
    public void Describe_SummarisesSetCriteria()
    {
        var text = SampleCriteria().Describe();

        Assert.Contains("Keywords: tracheal tube", text);
        Assert.Contains("Class I", text);
        Assert.Contains("Smart search", text);
        Assert.Equal("All notices", new SearchCriteria().Describe());
    }
}
