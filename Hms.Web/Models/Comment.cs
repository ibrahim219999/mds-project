namespace Hms.Web.Models;

/// <summary>A comment on a shared review (optionally about one notice), written by a customer or an employee.</summary>
public class Comment
{
    public int Id { get; set; }

    public int ReviewId { get; set; }
    public RiskReview? Review { get; set; }

    /// <summary>Set when the comment is about one specific notice in the review.</summary>
    public int? NoticeId { get; set; }
    public Notice? Notice { get; set; }

    public string AuthorId { get; set; } = string.Empty;
    public ApplicationUser? Author { get; set; }

    /// <summary>"Employee" or "Customer" at the time of writing.</summary>
    public string AuthorRole { get; set; } = string.Empty;

    public string Text { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Used for the employee's unread-comment indicator.</summary>
    public bool IsRead { get; set; }
}
