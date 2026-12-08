namespace Hms.Web.Models;

/// <summary>A search an employee has stored so it can be re-run later.</summary>
public class SavedSearch
{
    public int Id { get; set; }
    public string OwnerId { get; set; } = string.Empty;
    public ApplicationUser? Owner { get; set; }
    public string Name { get; set; } = string.Empty;

    /// <summary>The search criteria serialised as JSON.</summary>
    public string QueryJson { get; set; } = "{}";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
