using ClosedXML.Excel;
using Hms.Tests.Helpers;
using Hms.Web.Data.Seed;
using Hms.Web.Models.Enums;
using Hms.Web.Services.Research;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace Hms.Tests.Research;

/// <summary>Import of the FDA workbook: messy rows, duplicates, bad values, and the real dataset.</summary>
public class NoticeImporterTests
{
    private static readonly string[] Headers =
    {
        "PRODUCT CODE", "Product Code Name", "Regulation Number", "RECALL_NUMBER", "PRODUCT_DESCRIPTION", "TRADE_NAME",
        "RECALL_CLASS", "CENTER_CLASSIFICATION_DT", "POSTED_INTERNET_DT", "TERMINATION_DT", "FEI_NUMBER", "FIRM_NAME",
        "MANUFACTURER_RECALL_REASON"
    };

    /// <summary>Builds an in-memory workbook: header row, then whatever the caller adds.</summary>
    private static ExcelNoticeSource BuildSource(Action<IXLWorksheet> fillRows, string[]? headers = null)
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.AddWorksheet("Sheet1");
        var names = headers ?? Headers;
        for (var i = 0; i < names.Length; i++)
        {
            sheet.Cell(1, i + 1).Value = names[i];
        }

        fillRows(sheet);

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        var bytes = stream.ToArray();
        return new ExcelNoticeSource(() => new MemoryStream(bytes));
    }

    private static void SetRow(IXLWorksheet sheet, int row, string recallNumber, string recallClass = "2", string posted = "12/02/2015",
        string terminated = "", string trade = "Trade", string description = "Description")
    {
        sheet.Cell(row, 1).Value = "BSK";
        sheet.Cell(row, 2).Value = "CUFF, TRACHEAL TUBE";
        sheet.Cell(row, 3).Value = "868.5750";
        sheet.Cell(row, 4).Value = recallNumber;
        sheet.Cell(row, 5).Value = description;
        sheet.Cell(row, 6).Value = trade;
        sheet.Cell(row, 7).Value = recallClass;
        sheet.Cell(row, 8).Value = "12/02/2015";
        sheet.Cell(row, 9).Value = posted;
        sheet.Cell(row, 10).Value = terminated;
        sheet.Cell(row, 11).Value = 3001665800;
        sheet.Cell(row, 12).Value = "Firm";
        sheet.Cell(row, 13).Value = "Reason";
    }

    private static NoticeImporter MakeImporter(TestDb db, INoticeSource source) =>
        new(db.Context, source, NullLogger<NoticeImporter>.Instance);

    [Fact]
    public async Task Import_SkipsBlankRows_AndReportsSummary()
    {
        using var db = new TestDb();
        var source = BuildSource(s =>
        {
            SetRow(s, 3, "Z-0001-2020");
            SetRow(s, 6, "Z-0002-2020");
        });

        var summary = await MakeImporter(db, source).ImportAsync();

        Assert.Equal(new ImportSummary(2, 2, 0, 0), summary);
        Assert.Equal(2, await db.Context.Notices.CountAsync());
    }

    [Fact]
    public async Task Import_DuplicateRecallNumbersInFile_AreSkipped()
    {
        using var db = new TestDb();
        var source = BuildSource(s =>
        {
            SetRow(s, 2, "Z-0001-2020");
            SetRow(s, 3, "Z-0002-2020");
            SetRow(s, 4, "z-0001-2020");
        });

        var summary = await MakeImporter(db, source).ImportAsync();

        Assert.Equal(3, summary.RowsRead);
        Assert.Equal(2, summary.Imported);
        Assert.Equal(1, summary.SkippedDuplicate);
    }

    [Fact]
    public async Task Import_RecallNumbersAlreadyInDatabase_AreSkipped()
    {
        using var db = new TestDb();
        db.Context.Notices.Add(ResearchTestData.MakeNotice("Z-0001-2020"));
        await db.Context.SaveChangesAsync();
        var source = BuildSource(s =>
        {
            SetRow(s, 2, "Z-0001-2020");
            SetRow(s, 3, "Z-0009-2020");
        });

        var summary = await MakeImporter(db, source).ImportAsync();

        Assert.Equal(1, summary.Imported);
        Assert.Equal(1, summary.SkippedDuplicate);
        Assert.Equal(2, await db.Context.Notices.CountAsync());
    }

    [Fact]
    public async Task Import_BadDate_StillImportsRowWithNullDate()
    {
        using var db = new TestDb();
        var source = BuildSource(s => SetRow(s, 2, "Z-0001-2020", posted: "not a date"));

        var summary = await MakeImporter(db, source).ImportAsync();

        Assert.Equal(1, summary.Imported);
        var notice = await db.Context.Notices.SingleAsync();
        Assert.Null(notice.PostedDate);
        Assert.Equal(new DateTime(2015, 12, 2), notice.ClassificationDate);
    }

    [Fact]
    public async Task Import_MissingOrUnreadableClass_IsSkippedAsInvalid()
    {
        using var db = new TestDb();
        var source = BuildSource(s =>
        {
            SetRow(s, 2, "Z-0001-2020", recallClass: "");
            SetRow(s, 3, "Z-0002-2020", recallClass: "IV");
            SetRow(s, 4, "Z-0003-2020", recallClass: "1");
        });

        var summary = await MakeImporter(db, source).ImportAsync();

        Assert.Equal(new ImportSummary(3, 1, 0, 2), summary);
    }

    [Fact]
    public async Task Import_MissingRecallNumber_IsSkippedAsInvalid()
    {
        using var db = new TestDb();
        var source = BuildSource(s => SetRow(s, 2, "   "));

        var summary = await MakeImporter(db, source).ImportAsync();

        Assert.Equal(1, summary.SkippedInvalid);
        Assert.Empty(db.Context.Notices);
    }

    [Theory]
    [InlineData("1", RecallClass.ClassI)]
    [InlineData("2", RecallClass.ClassII)]
    [InlineData("3", RecallClass.ClassIII)]
    [InlineData("I", RecallClass.ClassI)]
    [InlineData("Class II", RecallClass.ClassII)]
    [InlineData(" class iii ", RecallClass.ClassIII)]
    public void ParseClass_AcceptsNumbersAndText(string text, RecallClass expected) =>
        Assert.Equal(expected, ExcelNoticeSource.ParseClass(text));

    [Fact]
    public async Task Import_MapsColumnsByHeaderName_NotPosition()
    {
        using var db = new TestDb();
        var reversed = Headers.Reverse().ToArray();
        var source = BuildSource(s =>
        {
            for (var i = 0; i < reversed.Length; i++)
            {
                s.Cell(2, i + 1).Value = reversed[i] switch
                {
                    "RECALL_NUMBER" => "Z-0007-2020",
                    "RECALL_CLASS" => "3",
                    "FIRM_NAME" => "Reverse Firm",
                    _ => "x"
                };
            }
        }, reversed);

        await MakeImporter(db, source).ImportAsync();

        var notice = await db.Context.Notices.SingleAsync();
        Assert.Equal("Z-0007-2020", notice.RecallNumber);
        Assert.Equal(RecallClass.ClassIII, notice.RecallClass);
        Assert.Equal("Reverse Firm", notice.FirmName);
    }

    [Fact]
    public async Task Import_ReadsRealExcelDates_AndKeepsLineBreaksInDescription()
    {
        using var db = new TestDb();
        var source = BuildSource(s =>
        {
            SetRow(s, 2, "Z-0001-2020", trade: "Trade\nName", description: "Line one\r\nLine two");
            s.Cell(2, 9).Value = new DateTime(2019, 7, 4);
        });

        await MakeImporter(db, source).ImportAsync();

        var notice = await db.Context.Notices.SingleAsync();
        Assert.Equal(new DateTime(2019, 7, 4), notice.PostedDate);
        Assert.Equal("Trade Name", notice.TradeName);
        Assert.Contains("\n", notice.ProductDescription);
        Assert.Equal("3001665800", notice.FeiNumber);
    }

    [Fact]
    public void Read_WithoutRecallNumberHeader_ThrowsInvalidData()
    {
        var source = BuildSource(_ => { }, new[] { "FOO", "BAR" });

        Assert.Throws<InvalidDataException>(() => source.Read());
    }

    [Fact]
    public async Task Import_RealDataset_ImportsMoreThan500Notices()
    {
        using var db = new TestDb();
        var path = Path.Combine(AppContext.BaseDirectory, "Data", "Seed", "FDAdataset.xlsx");

        var summary = await MakeImporter(db, ExcelNoticeSource.FromFile(path)).ImportAsync();

        Assert.True(summary.Imported > 500, summary.ToString());
        Assert.Equal(summary.RowsRead, summary.Imported + summary.SkippedDuplicate + summary.SkippedInvalid);
        Assert.Equal(summary.Imported, await db.Context.Notices.CountAsync());
        Assert.All(db.Context.Notices, n => Assert.False(string.IsNullOrWhiteSpace(n.RecallNumber)));
    }

    [Fact]
    public async Task Seeder_RunTwice_ImportsOnceAndCreatesOneDemoReview()
    {
        using var db = new TestDb();
        ResearchTestData.AddUsers(db.Context, "emp-0001");
        var path = Path.Combine(AppContext.BaseDirectory, "Data", "Seed", "FDAdataset.xlsx");
        var seeder = new NoticeSeeder(ExcelNoticeSource.FromFile(path), NullLoggerFactory.Instance);

        await seeder.SeedAsync(db.Context, null!);
        var noticeCount = await db.Context.Notices.CountAsync();
        await seeder.SeedAsync(db.Context, null!);

        Assert.Equal(noticeCount, await db.Context.Notices.CountAsync());
        var review = await db.Context.RiskReviews.Include(r => r.ReviewNotices).SingleAsync();
        Assert.Equal(NoticeSeeder.DemoReviewTitle, review.Title);
        Assert.Equal("emp-0001", review.CreatedById);
        Assert.NotEmpty(review.ReviewNotices);
    }

    [Fact]
    public async Task Seeder_WhenDatasetIsMissing_DoesNotThrow()
    {
        using var db = new TestDb();
        var missing = ExcelNoticeSource.FromFile(Path.Combine(AppContext.BaseDirectory, "no-such-file.xlsx"));

        await new NoticeSeeder(missing, NullLoggerFactory.Instance).SeedAsync(db.Context, null!);

        Assert.Empty(db.Context.Notices);
    }
}
