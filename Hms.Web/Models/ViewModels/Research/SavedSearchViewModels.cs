using System.ComponentModel.DataAnnotations;

namespace Hms.Web.Models.ViewModels.Research;

/// <summary>Posted by the "Save this search" form on the Search page.</summary>
public class SaveSearchRequest
{
    [Required(ErrorMessage = "Please name the saved search.")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    public SearchCriteria Criteria { get; set; } = new();
}

/// <summary>A row in the saved searches list.</summary>
public class SavedSearchListItem
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Summary { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public bool IsReadable { get; init; } = true;
}

/// <summary>A saved search ready to be re-run. Criteria is null when the stored JSON is damaged.</summary>
public record SavedSearchRun(int Id, string Name, SearchCriteria? Criteria);
