namespace Hms.Web.Models.ViewModels.Research;

public class NoticeDetailsViewModel
{
    public Notice Notice { get; init; } = new();
    public IReadOnlyList<ReviewOption> InReviews { get; init; } = Array.Empty<ReviewOption>();
    public IReadOnlyList<ReviewOption> AvailableReviews { get; init; } = Array.Empty<ReviewOption>();
    public IReadOnlyList<RelatedNotice> Related { get; init; } = Array.Empty<RelatedNotice>();
}

public class RelatedNotice
{
    public NoticeListItem Item { get; init; } = new();
    public double Score { get; init; }
    public bool SameProductCode { get; init; }
    public IReadOnlyList<string> SharedTerms { get; init; } = Array.Empty<string>();
}
