using Hms.Web.Models;
using Hms.Web.Models.ViewModels.Research;

namespace Hms.Web.Services.Research;

/// <summary>Turns notice entities into the lighter list items used by result tables.</summary>
public static class NoticeMapper
{
    private const int SnippetLength = 180;

    public static NoticeListItem ToListItem(Notice notice) => new()
    {
        Id = notice.Id,
        RecallNumber = notice.RecallNumber,
        TradeName = notice.TradeName,
        ProductCode = notice.ProductCode,
        ProductCodeName = notice.ProductCodeName,
        FirmName = notice.FirmName,
        RecallClass = notice.RecallClass,
        PostedDate = notice.PostedDate,
        ClassificationDate = notice.ClassificationDate,
        TerminationDate = notice.TerminationDate,
        Snippet = Snippet(notice.ProductDescription, SnippetLength)
    };

    /// <summary>Collapses whitespace (including line breaks) and shortens the text with an ellipsis if needed.</summary>
    public static string Snippet(string? text, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return string.Empty;
        }

        var singleLine = string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        return singleLine.Length <= maxLength ? singleLine : singleLine[..maxLength].TrimEnd() + "...";
    }
}
