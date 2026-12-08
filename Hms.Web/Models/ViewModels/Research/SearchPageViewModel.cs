namespace Hms.Web.Models.ViewModels.Research;

/// <summary>Everything the Search and Notices pages need: the form, the results (null before a valid search), and drop-down data.</summary>
public class SearchPageViewModel
{
    public SearchCriteria Criteria { get; init; } = new();
    public SearchResult? Result { get; init; }
    public IReadOnlyList<ProductCodeOption> ProductCodes { get; init; } = Array.Empty<ProductCodeOption>();
    public IReadOnlyList<ReviewOption> MyReviews { get; init; } = Array.Empty<ReviewOption>();
}
