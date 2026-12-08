namespace Hms.Web.Models.ViewModels.Research;

/// <summary>A notice with the employee's reviews it belongs to, the reviews it could be added to, and related notices.</summary>
public class NoticeDetailsViewModel
{
    public Notice Notice { get; init; } = new();
    public IReadOnlyList<ReviewOption> InReviews { get; init; } = Array.Empty<ReviewOption>();
    public IReadOnlyList<ReviewOption> AvailableReviews { get; init; } = Array.Empty<ReviewOption>();
    public IReadOnlyList<RelatedNotice> Related { get; init; } = Array.Empty<RelatedNotice>();
}

/// <summary>A notice that resembles another one, with the reason shown to the employee.</summary>
public class RelatedNotice
{
    public NoticeListItem Item { get; init; } = new();
    public double Score { get; init; }
    public bool SameProductCode { get; init; }
    public IReadOnlyList<string> SharedTerms { get; init; } = Array.Empty<string>();
}
