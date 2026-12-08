using Hms.Web.Models.Enums;

namespace Hms.Web.Models.ViewModels.Collab;

/// <summary>Data for the printable report and the PDF of one risk review.</summary>
public class ReportViewModel
{
    public int ReviewId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Device { get; set; } = string.Empty;
    public string Findings { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string PreparedBy { get; set; } = string.Empty;
    public DateTime GeneratedAt { get; set; }
    public int TotalNotices { get; set; }
    public int HighCount { get; set; }
    public int MediumCount { get; set; }
    public int LowCount { get; set; }
    public int NotRatedCount { get; set; }
    public IReadOnlyList<string> SharedWith { get; set; } = Array.Empty<string>();
    public IReadOnlyList<ReportNoticeRow> Notices { get; set; } = Array.Empty<ReportNoticeRow>();
}

/// <summary>One notice line in the report.</summary>
public record ReportNoticeRow(
    string RecallNumber,
    string TradeName,
    string FirmName,
    RecallClass RecallClass,
    DateTime? PostedDate,
    string RecallReason,
    RelevanceRating Relevance,
    string EmployeeComment);
