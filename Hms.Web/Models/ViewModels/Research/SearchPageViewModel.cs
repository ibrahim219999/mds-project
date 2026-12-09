namespace Hms.Web.Models.ViewModels.Research;

public class SearchPageViewModel
{
    public SearchCriteria Criteria { get; init; } = new();
    public SearchResult? Result { get; init; }
    public IReadOnlyList<ProductCodeOption> ProductCodes { get; init; } = Array.Empty<ProductCodeOption>();
    public IReadOnlyList<ReviewOption> MyReviews { get; init; } = Array.Empty<ReviewOption>();
}
