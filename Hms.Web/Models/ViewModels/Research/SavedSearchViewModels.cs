using System.ComponentModel.DataAnnotations;

namespace Hms.Web.Models.ViewModels.Research;

public class SaveSearchRequest
{
    [Required(ErrorMessage = "Please name the saved search.")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    public SearchCriteria Criteria { get; set; } = new();
}

public class SavedSearchListItem
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Summary { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public bool IsReadable { get; init; } = true;
}

public record SavedSearchRun(int Id, string Name, SearchCriteria? Criteria);
