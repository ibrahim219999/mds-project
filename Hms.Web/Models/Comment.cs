namespace Hms.Web.Models;

public class Comment
{
    public int Id { get; set; }

    public int ReviewId { get; set; }
    public RiskReview? Review { get; set; }

    public int? NoticeId { get; set; }
    public Notice? Notice { get; set; }

    public string AuthorId { get; set; } = string.Empty;
    public ApplicationUser? Author { get; set; }

    public string AuthorRole { get; set; } = string.Empty;

    public string Text { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsRead { get; set; }
}
