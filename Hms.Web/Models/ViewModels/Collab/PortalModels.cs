using Hms.Web.Models.Enums;

namespace Hms.Web.Models.ViewModels.Collab;

public record PortalIndexItem(int ReviewId, string Title, string Device, DateTime SharedAt, string SharedByName, int CommentCount);

public class PortalReviewViewModel
{
    public int ReviewId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Device { get; set; } = string.Empty;
    public string Findings { get; set; } = string.Empty;
    public string SharedByName { get; set; } = string.Empty;
    public DateTime SharedAt { get; set; }
    public IReadOnlyList<PortalNoticeItem> Notices { get; set; } = Array.Empty<PortalNoticeItem>();
    public IReadOnlyList<CommentItem> Comments { get; set; } = Array.Empty<CommentItem>();
    public IReadOnlyList<NoticeOption> NoticeOptions { get; set; } = Array.Empty<NoticeOption>();
    public CommentInputModel NewComment { get; set; } = new();
}

public record PortalNoticeItem(
    int NoticeId,
    string RecallNumber,
    string TradeName,
    string ProductDescription,
    string ProductCode,
    string ProductCodeName,
    string FirmName,
    RecallClass RecallClass,
    DateTime? PostedDate,
    DateTime? ClassificationDate,
    DateTime? TerminationDate,
    string RecallReason,
    RelevanceRating Relevance,
    string EmployeeComment);
