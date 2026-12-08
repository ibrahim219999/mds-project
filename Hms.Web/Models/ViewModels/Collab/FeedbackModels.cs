namespace Hms.Web.Models.ViewModels.Collab;

/// <summary>One row of the employee's feedback overview (a review with shares or comments).</summary>
public record FeedbackIndexItem(int ReviewId, string Title, string Status, int ActiveShares, int CommentCount, int UnreadCount, DateTime? LastActivity);

/// <summary>The employee's feedback page for one review: the whole thread plus the reply form.</summary>
public class FeedbackReviewViewModel
{
    public int ReviewId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int UnreadCount { get; set; }
    public IReadOnlyList<string> SharedWith { get; set; } = Array.Empty<string>();
    public IReadOnlyList<CommentItem> Comments { get; set; } = Array.Empty<CommentItem>();
    public IReadOnlyList<NoticeOption> NoticeOptions { get; set; } = Array.Empty<NoticeOption>();
    public CommentInputModel Reply { get; set; } = new();
}
