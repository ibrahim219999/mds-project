using System.ComponentModel.DataAnnotations;
using Hms.Web.Models.Enums;

namespace Hms.Web.Models.ViewModels.Research;

public class ReviewInput
{
    [Required(ErrorMessage = "Please give the review a title.")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [StringLength(200)]
    [Display(Name = "Device under review")]
    public string? DeviceUnderReview { get; set; }

    [StringLength(4000)]
    public string? Description { get; set; }
}

public class FindingsInput
{
    [StringLength(8000)]
    public string? Findings { get; set; }
}

public class ReviewNoticeInput
{
    [EnumDataType(typeof(RelevanceRating))]
    public RelevanceRating Relevance { get; set; }

    [StringLength(4000)]
    [Display(Name = "Comment")]
    public string? EmployeeComment { get; set; }
}

public class AddNoticesInput
{
    [Range(1, int.MaxValue, ErrorMessage = "Please choose a review.")]
    public int ReviewId { get; set; }

    public List<int> NoticeIds { get; set; } = new();

    public string? ReturnUrl { get; set; }
}

public class ReviewListItem
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string DeviceUnderReview { get; init; } = string.Empty;
    public ReviewStatus Status { get; init; }
    public int NoticeCount { get; init; }
    public int HighCount { get; init; }
    public DateTime UpdatedAt { get; init; }
}

public record RelevanceSummary(int High, int Medium, int Low, int NotRated)
{
    public int Total => High + Medium + Low + NotRated;
}

public class ReviewNoticeItem
{
    public int NoticeId { get; init; }
    public string RecallNumber { get; init; } = string.Empty;
    public string TradeName { get; init; } = string.Empty;
    public string ProductCodeName { get; init; } = string.Empty;
    public string FirmName { get; init; } = string.Empty;
    public RecallClass RecallClass { get; init; }
    public RelevanceRating Relevance { get; init; }
    public string EmployeeComment { get; init; } = string.Empty;
    public DateTime AddedAt { get; init; }
}

public class ReviewDetailsViewModel
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string DeviceUnderReview { get; init; } = string.Empty;
    public string Findings { get; init; } = string.Empty;
    public ReviewStatus Status { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
    public IReadOnlyList<ReviewNoticeItem> Notices { get; init; } = Array.Empty<ReviewNoticeItem>();
    public RelevanceSummary Summary { get; init; } = new(0, 0, 0, 0);
}
