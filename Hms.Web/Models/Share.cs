namespace Hms.Web.Models;

/// <summary>Grants one customer access to one review. A non-null RevokedAt means access was withdrawn.</summary>
public class Share
{
    public int Id { get; set; }

    public int ReviewId { get; set; }
    public RiskReview? Review { get; set; }

    public string CustomerId { get; set; } = string.Empty;
    public ApplicationUser? Customer { get; set; }

    public string SharedById { get; set; } = string.Empty;
    public ApplicationUser? SharedBy { get; set; }

    public DateTime SharedAt { get; set; } = DateTime.UtcNow;
    public DateTime? RevokedAt { get; set; }

    public bool IsActive => RevokedAt == null;
}
