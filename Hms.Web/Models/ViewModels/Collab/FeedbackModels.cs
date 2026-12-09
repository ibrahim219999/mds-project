namespace Hms.Web.Models.ViewModels.Collab;

public record FeedbackIndexItem(int ReviewId, string Title, string Status, int ActiveShares, int CommentCount, int UnreadCount, DateTime? LastActivity);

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
