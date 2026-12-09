using Hms.Web.Models.Enums;

namespace Hms.Web.Models.ViewModels.Research;

public class NoticeListItem
{
    public int Id { get; init; }
    public string RecallNumber { get; init; } = string.Empty;
    public string TradeName { get; init; } = string.Empty;
    public string ProductCode { get; init; } = string.Empty;
    public string ProductCodeName { get; init; } = string.Empty;
    public string FirmName { get; init; } = string.Empty;
    public RecallClass RecallClass { get; init; }
    public DateTime? PostedDate { get; init; }
    public DateTime? ClassificationDate { get; init; }
    public DateTime? TerminationDate { get; init; }

    public string Snippet { get; init; } = string.Empty;

    public double? Score { get; set; }
    public IReadOnlyList<string> Matches { get; set; } = Array.Empty<string>();

    public bool IsOngoing => TerminationDate == null;
}
