using System.Globalization;
using System.Text.RegularExpressions;
using ClosedXML.Excel;
using Hms.Web.Models;
using Hms.Web.Models.Enums;

namespace Hms.Web.Services.Research;

/// <summary>
/// Reads the FDA recall dataset from an Excel workbook. Columns are found by header name (not position),
/// blank rows are ignored, and messy values (text dates, textual classes, line breaks) are normalised.
/// </summary>
public sealed class ExcelNoticeSource : INoticeSource
{
    private const string DefaultSheetName = "Sheet1";
    private const int HeaderSearchRows = 10;

    private static readonly string[] DateFormats = { "MM/dd/yyyy", "M/d/yyyy", "yyyy-MM-dd", "M/d/yy" };

    private static readonly Dictionary<string, Column> HeaderNames = new()
    {
        ["PRODUCTCODE"] = Column.ProductCode,
        ["PRODUCTCODENAME"] = Column.ProductCodeName,
        ["REGULATIONNUMBER"] = Column.RegulationNumber,
        ["RECALLNUMBER"] = Column.RecallNumber,
        ["PRODUCTDESCRIPTION"] = Column.ProductDescription,
        ["TRADENAME"] = Column.TradeName,
        ["RECALLCLASS"] = Column.RecallClass,
        ["CENTERCLASSIFICATIONDT"] = Column.ClassificationDate,
        ["POSTEDINTERNETDT"] = Column.PostedDate,
        ["TERMINATIONDT"] = Column.TerminationDate,
        ["FEINUMBER"] = Column.FeiNumber,
        ["FIRMNAME"] = Column.FirmName,
        ["MANUFACTURERRECALLREASON"] = Column.RecallReason
    };

    private readonly Func<Stream> _openStream;
    private readonly string _sheetName;

    public ExcelNoticeSource(Func<Stream> openStream, string sheetName = DefaultSheetName)
    {
        _openStream = openStream;
        _sheetName = sheetName;
    }

    private enum Column
    {
        ProductCode,
        ProductCodeName,
        RegulationNumber,
        RecallNumber,
        ProductDescription,
        TradeName,
        RecallClass,
        ClassificationDate,
        PostedDate,
        TerminationDate,
        FeiNumber,
        FirmName,
        RecallReason
    }

    /// <summary>Creates a source that reads the workbook at the given path.</summary>
    public static ExcelNoticeSource FromFile(string path) =>
        new(() => new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read));

    public NoticeReadResult Read()
    {
        using var stream = _openStream();
        using var workbook = new XLWorkbook(stream);

        var sheet = workbook.Worksheets.FirstOrDefault(w => w.Name == _sheetName) ?? workbook.Worksheets.FirstOrDefault()
            ?? throw new InvalidDataException("The workbook has no worksheets.");

        var lastRow = sheet.LastRowUsed()?.RowNumber() ?? 0;
        var (headerRow, columns) = FindHeader(sheet, lastRow);

        var notices = new List<Notice>();
        var rowsRead = 0;
        var invalid = 0;

        for (var row = headerRow + 1; row <= lastRow; row++)
        {
            if (columns.Values.All(c => sheet.Cell(row, c).IsEmpty()))
            {
                continue;
            }

            rowsRead++;
            var notice = ParseRow(sheet, row, columns);
            if (notice == null)
            {
                invalid++;
            }
            else
            {
                notices.Add(notice);
            }
        }

        return new NoticeReadResult(notices, rowsRead, invalid);
    }

    private static (int HeaderRow, Dictionary<Column, int> Columns) FindHeader(IXLWorksheet sheet, int lastRow)
    {
        for (var row = 1; row <= Math.Min(HeaderSearchRows, lastRow); row++)
        {
            var columns = new Dictionary<Column, int>();
            foreach (var cell in sheet.Row(row).CellsUsed())
            {
                var key = Regex.Replace(cell.GetString().ToUpperInvariant(), "[^A-Z0-9]", string.Empty);
                if (HeaderNames.TryGetValue(key, out var column))
                {
                    columns.TryAdd(column, cell.Address.ColumnNumber);
                }
            }

            if (columns.ContainsKey(Column.RecallNumber) && columns.ContainsKey(Column.RecallClass))
            {
                return (row, columns);
            }
        }

        throw new InvalidDataException("No header row containing RECALL_NUMBER and RECALL_CLASS was found.");
    }

    /// <summary>Builds a notice from one row, or returns null if the row has no recall number or no readable class.</summary>
    private static Notice? ParseRow(IXLWorksheet sheet, int row, Dictionary<Column, int> columns)
    {
        string Text(Column column) => columns.TryGetValue(column, out var c) ? sheet.Cell(row, c).GetString().Trim() : string.Empty;
        string Line(Column column, int max) => Clip(Regex.Replace(Text(column), @"\s+", " "), max);
        DateTime? Date(Column column) => columns.TryGetValue(column, out var c) ? ParseDate(sheet.Cell(row, c)) : null;

        var recallNumber = Line(Column.RecallNumber, 40);
        var recallClass = ParseClass(Text(Column.RecallClass));
        if (recallNumber.Length == 0 || recallClass == null)
        {
            return null;
        }

        return new Notice
        {
            RecallNumber = recallNumber,
            ProductCode = Line(Column.ProductCode, 20),
            ProductCodeName = Line(Column.ProductCodeName, 300),
            RegulationNumber = Line(Column.RegulationNumber, 40),
            ProductDescription = Text(Column.ProductDescription),
            TradeName = Line(Column.TradeName, 500),
            RecallClass = recallClass.Value,
            ClassificationDate = Date(Column.ClassificationDate),
            PostedDate = Date(Column.PostedDate),
            TerminationDate = Date(Column.TerminationDate),
            FeiNumber = Line(Column.FeiNumber, 40),
            FirmName = Line(Column.FirmName, 300),
            RecallReason = Text(Column.RecallReason)
        };
    }

    /// <summary>Accepts 1, 2, 3, "II", "Class 2", "class iii" and so on. Anything else is unreadable.</summary>
    public static RecallClass? ParseClass(string text)
    {
        var value = Regex.Replace(text.ToUpperInvariant(), @"CLASS|\s", string.Empty);
        return value switch
        {
            "1" or "I" => RecallClass.ClassI,
            "2" or "II" => RecallClass.ClassII,
            "3" or "III" => RecallClass.ClassIII,
            _ => null
        };
    }

    /// <summary>Reads a true Excel date, an Excel serial number, or text such as 12/02/2015. Blank or bad values give null.</summary>
    internal static DateTime? ParseDate(IXLCell cell)
    {
        if (cell.IsEmpty())
        {
            return null;
        }

        if (cell.DataType == XLDataType.DateTime)
        {
            return cell.GetDateTime();
        }

        if (cell.DataType == XLDataType.Number)
        {
            var serial = cell.GetDouble();
            return serial is > 1 and < 80000 ? DateTime.FromOADate(serial) : null;
        }

        var text = cell.GetString().Trim();
        return DateTime.TryParseExact(text, DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? date
            : null;
    }

    private static string Clip(string value, int max) => value.Length <= max ? value : value[..max];
}
