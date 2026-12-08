using Hms.Web.Models.Enums;

namespace Hms.Web.Models;

/// <summary>An employee's risk review: a stored collection of relevant notices plus findings.</summary>
public class RiskReview
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    /// <summary>The device or product line the review is about.</summary>
    public string DeviceUnderReview { get; set; } = string.Empty;

    /// <summary>The employee's written findings / conclusion.</summary>
    public string Findings { get; set; } = string.Empty;

    public ReviewStatus Status { get; set; } = ReviewStatus.Draft;

    public string CreatedById { get; set; } = string.Empty;
    public ApplicationUser? CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<ReviewNotice> ReviewNotices { get; set; } = new List<ReviewNotice>();
    public ICollection<Share> Shares { get; set; } = new List<Share>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
