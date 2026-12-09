namespace Hms.Web.Models.ViewModels.Collab;

public class AuditPageViewModel
{
    public IReadOnlyList<AuditRow> Entries { get; set; } = Array.Empty<AuditRow>();
    public IReadOnlyList<NoticeOption> ReviewOptions { get; set; } = Array.Empty<NoticeOption>();
    public int? ReviewId { get; set; }
    public int Page { get; set; } = 1;
    public int PageCount { get; set; } = 1;
    public int TotalEntries { get; set; }
}

public record AuditRow(DateTime Timestamp, string UserName, string Action, int? ReviewId, string? ReviewTitle, string Details);
