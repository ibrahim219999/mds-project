using Hms.Web.Models.Enums;

namespace Hms.Web.Models;

public class ReviewNotice
{
    public int ReviewId { get; set; }
    public RiskReview? Review { get; set; }

    public int NoticeId { get; set; }
    public Notice? Notice { get; set; }

    public RelevanceRating Relevance { get; set; } = RelevanceRating.NotRated;

    public string EmployeeComment { get; set; } = string.Empty;

    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
}
