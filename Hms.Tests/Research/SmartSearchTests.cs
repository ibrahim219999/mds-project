using Hms.Tests.Helpers;
using Hms.Web.Models;
using Hms.Web.Models.ViewModels.Research;
using Hms.Web.Services.Research;
using Hms.Web.Services.Research.Smart;

namespace Hms.Tests.Research;

/// <summary>Smart search: synonyms, typo tolerance, ranking, explanations and related notices (user story US6).</summary>
public class SmartSearchTests
{
    private static SmartSearchService MakeService(TestDb db) =>
        new(db.Context, new SearchService(db.Context), new NoticeIndexCache(), SynonymDictionary.Default);

    private static List<Notice> SeedDevices(TestDb db) => ResearchTestData.Seed(db.Context,
        ResearchTestData.MakeNotice("S-0001", "PaceMaster Pacemaker", "External pacemaker with leads.", "DRO", "PACEMAKER, CARDIAC, EXTERNAL",
            "Cardio Co", "Lead may fracture.", posted: new DateTime(2020, 1, 1)),
        ResearchTestData.MakeNotice("S-0002", "HeartBeat Unit", "Cardiac pulse generator battery may deplete early.", "DXY", "GENERATOR, PULSE",
            "Pulse Inc", "Battery depletion.", posted: new DateTime(2020, 2, 1)),
        ResearchTestData.MakeNotice("S-0003", "Shock Unit 5", "Automated external defibrillator may fail to charge.", "LDD", "DEFIBRILLATOR, EXTERNAL",
            "Shock Ltd", "Charging failure.", posted: new DateTime(2020, 3, 1)),
        ResearchTestData.MakeNotice("S-0004", "Hip Stem Pro", "Femoral stem of a hip prosthesis.", "JDI", "PROSTHESIS, HIP",
            "Ortho Corp", "Stem may loosen.", posted: new DateTime(2020, 4, 1)),
        ResearchTestData.MakeNotice("S-0005", "Infusion Pump 7", "Syringe pump delivers wrong rate.", "FRN", "PUMP, INFUSION",
            "Flow Co", "Software error.", posted: new DateTime(2020, 5, 1)),
        ResearchTestData.MakeNotice("S-0006", "Vent One", "Hospital ventilator with alarm.", "CBK", "VENTILATOR, CONTINUOUS",
            "Breath Co", "Alarm may fail.", posted: new DateTime(2020, 6, 1)),
        ResearchTestData.MakeNotice("S-0007", "Pace Lead Kit", "Pacemaker lead extension, pacemaker accessory.", "DRO", "PACEMAKER, CARDIAC, EXTERNAL",
            "Cardio Co", "Lead may fracture.", posted: new DateTime(2020, 7, 1)));

    [Theory]
    [InlineData("cat", "cat", 0)]
    [InlineData("cat", "cut", 1)]
    [InlineData("kitten", "sitting", 3)]
    [InlineData("pacemaker", "pacemakr", 1)]
    [InlineData("", "abc", 3)]
    public void Levenshtein_ReturnsEditDistance(string a, string b, int expected) =>
        Assert.Equal(expected, TextDistance.Levenshtein(a, b));

    [Fact]
    public void Levenshtein_StopsEarly_WhenDistanceExceedsLimit() =>
        Assert.Equal(2, TextDistance.Levenshtein("catheter", "ventilator", 1));

    [Theory]
    [InlineData(3, 0)]
    [InlineData(4, 1)]
    [InlineData(6, 1)]
    [InlineData(7, 2)]
    [InlineData(12, 2)]
    public void AllowedTypos_FollowsWordLength(int length, int expected) =>
        Assert.Equal(expected, TextDistance.AllowedTypos(length));

    [Fact]
    public void SynonymDictionary_HasAtLeast25Groups_AndLooksUpBothDirections()
    {
        var dictionary = SynonymDictionary.Default;

        Assert.True(SynonymDictionary.DefaultGroupCount >= 25);
        Assert.Contains("cardiac pulse generator", dictionary.GetSynonyms("pacemaker"));
        Assert.Contains("pacemaker", dictionary.GetSynonyms("cardiac pulse generator"));
        Assert.Contains("defibrillator", dictionary.GetSynonyms("defib"));
        Assert.Empty(dictionary.GetSynonyms("unrelatedword"));
    }

    [Fact]
    public void TextNormaliser_StemsPlurals_AndIgnoresPunctuationAndCase()
    {
        Assert.Equal(new[] { "device", "battery", "glass", "status" }, TextNormaliser.Tokenise("Devices, BATTERIES; glass! status"));
        Assert.Equal(" x ray unit ", TextNormaliser.ToPaddedText("X-Ray units"));
    }

    [Fact]
    public async Task Smart_Synonym_FindsNoticesThatNeverUseTheTypedWord()
    {
        using var db = new TestDb();
        SeedDevices(db);

        var result = await MakeService(db).SearchAsync(new SearchCriteria { Q = "pacemaker", Smart = true });

        Assert.Contains(result.Items, i => i.RecallNumber == "S-0002");
        Assert.Contains(result.Items, i => i.RecallNumber == "S-0001");
    }

    [Fact]
    public async Task Smart_AbbreviationSynonym_FindsDefibrillator()
    {
        using var db = new TestDb();
        SeedDevices(db);

        var result = await MakeService(db).SearchAsync(new SearchCriteria { Q = "defib", Smart = true });

        var item = Assert.Single(result.Items);
        Assert.Equal("S-0003", item.RecallNumber);
        Assert.Contains(item.Matches, m => m.Contains("synonym"));
    }

    [Fact]
    public async Task Smart_Typo_IsCorrectedAgainstTheDataVocabulary()
    {
        using var db = new TestDb();
        SeedDevices(db);

        var result = await MakeService(db).SearchAsync(new SearchCriteria { Q = "pacemakr", Smart = true });

        Assert.NotEmpty(result.Items);
        Assert.Contains(result.Items, i => i.RecallNumber == "S-0001");
        Assert.Contains(result.Notes, n => n.Contains("pacemakr") && n.Contains("pacemaker"));
        Assert.Contains(result.Items.First().Matches, m => m.Contains("typo fixed"));
    }

    [Fact]
    public async Task Smart_ShortWords_AreNotTypoCorrected()
    {
        using var db = new TestDb();
        SeedDevices(db);

        var result = await MakeService(db).SearchAsync(new SearchCriteria { Q = "hup", Smart = true });

        Assert.Empty(result.Items);
    }

    [Fact]
    public async Task Smart_ResultsAreRankedByFieldWeight_TradeNameFirst()
    {
        using var db = new TestDb();
        SeedDevices(db);

        var result = await MakeService(db).SearchAsync(new SearchCriteria { Q = "pacemaker", Smart = true });

        var ranked = result.Items.Where(i => i.RecallNumber is "S-0001" or "S-0002" or "S-0007").ToList();
        Assert.Equal("S-0001", ranked.First().RecallNumber);
        Assert.Equal("S-0002", ranked.Last().RecallNumber);
        Assert.True(result.Items.Zip(result.Items.Skip(1)).All(p => p.First.Score >= p.Second.Score));
    }

    [Fact]
    public async Task Smart_ExplainsWhyANoticeMatched()
    {
        using var db = new TestDb();
        SeedDevices(db);

        var result = await MakeService(db).SearchAsync(new SearchCriteria { Q = "ventilator", Smart = true });

        var item = result.Items.First(i => i.RecallNumber == "S-0006");
        Assert.True(item.Score > 0);
        Assert.Contains(item.Matches, m => m.StartsWith("\"ventilator\" in") && m.Contains("product code name"));
    }

    [Fact]
    public async Task Smart_MultiWordPhrase_UsesPhraseSynonyms()
    {
        using var db = new TestDb();
        SeedDevices(db);

        var result = await MakeService(db).SearchAsync(new SearchCriteria { Q = "infusion pump", Smart = true });

        Assert.Equal("S-0005", Assert.Single(result.Items).RecallNumber);
        Assert.Contains(result.Items.First().Matches, m => m.Contains("infusion pump"));
    }

    [Fact]
    public async Task Smart_WhenNoNoticeMatchesAllTerms_FallsBackToSomeTerms()
    {
        using var db = new TestDb();
        SeedDevices(db);

        var result = await MakeService(db).SearchAsync(new SearchCriteria { Q = "ventilator hip", Smart = true });

        Assert.True(result.IsRelaxed);
        Assert.Equal(2, result.TotalCount);
    }

    [Fact]
    public async Task Smart_AllTermsMatching_IsNotRelaxed()
    {
        using var db = new TestDb();
        SeedDevices(db);

        var result = await MakeService(db).SearchAsync(new SearchCriteria { Q = "hip stem", Smart = true });

        Assert.False(result.IsRelaxed);
        Assert.Equal("S-0004", Assert.Single(result.Items).RecallNumber);
    }

    [Fact]
    public async Task Smart_FiltersStillApply()
    {
        using var db = new TestDb();
        SeedDevices(db);

        var result = await MakeService(db).SearchAsync(new SearchCriteria { Q = "pacemaker", Smart = true, ProductCode = "DRO" });

        Assert.All(result.Items, i => Assert.Equal("DRO", i.ProductCode));
        Assert.DoesNotContain(result.Items, i => i.RecallNumber == "S-0002");
    }

    [Fact]
    public async Task Smart_EmptyOrStopWordQuery_ListsEverything()
    {
        using var db = new TestDb();
        SeedDevices(db);
        var service = MakeService(db);

        var empty = await service.SearchAsync(new SearchCriteria { Smart = true });
        var stopWords = await service.SearchAsync(new SearchCriteria { Q = "the of", Smart = true });

        Assert.Equal(7, empty.TotalCount);
        Assert.Equal(7, stopWords.TotalCount);
        Assert.True(empty.IsSmart);
    }

    [Fact]
    public async Task Smart_SortByDate_OverridesRelevanceOrder()
    {
        using var db = new TestDb();
        SeedDevices(db);

        var result = await MakeService(db).SearchAsync(new SearchCriteria { Q = "pacemaker", Smart = true, Sort = SearchSort.Oldest });

        Assert.Equal("S-0001", result.Items.First().RecallNumber);
        Assert.Equal(result.Items.OrderBy(i => i.PostedDate).Select(i => i.Id), result.Items.Select(i => i.Id));
    }

    [Fact]
    public async Task Smart_PageBeyondLast_IsClamped()
    {
        using var db = new TestDb();
        SeedDevices(db);

        var result = await MakeService(db).SearchAsync(new SearchCriteria { Smart = true, Q = "pacemaker", Page = 50 }, pageSize: 2);

        Assert.Equal(result.TotalPages, result.Page);
        Assert.NotEmpty(result.Items);
    }

    [Fact]
    public async Task Related_RanksSameProductCodeAndSharedTermsFirst_AndExcludesItself()
    {
        using var db = new TestDb();
        var notices = SeedDevices(db);

        var related = await MakeService(db).GetRelatedAsync(notices[0].Id);

        Assert.DoesNotContain(related, r => r.Item.Id == notices[0].Id);
        Assert.Equal("S-0007", related.First().Item.RecallNumber);
        Assert.True(related.First().SameProductCode);
        Assert.NotEmpty(related.First().SharedTerms);
        Assert.True(related.Count <= 5);
    }

    [Fact]
    public async Task Related_UnknownNotice_ReturnsNothing()
    {
        using var db = new TestDb();
        SeedDevices(db);

        Assert.Empty(await MakeService(db).GetRelatedAsync(424242));
    }

    [Fact]
    public async Task IndexCache_RebuildsWhenNoticeCountChanges()
    {
        using var db = new TestDb();
        SeedDevices(db);
        var cache = new NoticeIndexCache();

        var first = await cache.GetAsync(db.Context);
        var same = await cache.GetAsync(db.Context);
        db.Context.Notices.Add(ResearchTestData.MakeNotice("S-0100", "New Device"));
        await db.Context.SaveChangesAsync();
        var rebuilt = await cache.GetAsync(db.Context);

        Assert.Same(first, same);
        Assert.NotSame(first, rebuilt);
        Assert.Equal(8, rebuilt.Count);
    }
}
