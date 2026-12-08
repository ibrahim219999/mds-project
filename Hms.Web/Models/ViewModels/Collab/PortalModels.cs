using Hms.Web.Models.Enums;

namespace Hms.Web.Models.ViewModels.Collab;

/// <summary>One row of the customer's "shared with me" list.</summary>
public record PortalIndexItem(int ReviewId, string Title, string Device, DateTime SharedAt, string SharedByName, int CommentCount);

/// <summary>The read-only review page a customer sees.</summary>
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

/// <summary>A notice with the employee's rating and comment, as shown to a customer.</summary>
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
