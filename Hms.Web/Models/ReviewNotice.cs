using Hms.Web.Models.Enums;

namespace Hms.Web.Models;

/// <summary>Join entity: a notice selected into a review, with the employee's rating and comment.</summary>
public class ReviewNotice
{
    public int ReviewId { get; set; }
    public RiskReview? Review { get; set; }

    public int NoticeId { get; set; }
    public Notice? Notice { get; set; }

    public RelevanceRating Relevance { get; set; } = RelevanceRating.NotRated;

    /// <summary>The employee's comment on this notice within this review.</summary>
    public string EmployeeComment { get; set; } = string.Empty;

    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
}
