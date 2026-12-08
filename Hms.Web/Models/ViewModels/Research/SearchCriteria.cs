using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.Json.Serialization;
using Hms.Web.Models.Enums;

namespace Hms.Web.Models.ViewModels.Research;

/// <summary>
/// Everything the employee can set on the search form. It is bound from the query string, validated on
/// the server, and serialised to JSON when a search is saved (the page number is not part of a saved search).
/// </summary>
public class SearchCriteria : IValidatableObject
{
    public const int MaxQueryLength = 200;

    [StringLength(MaxQueryLength)]
    [Display(Name = "Keywords")]
    public string? Q { get; set; }

    [EnumDataType(typeof(RecallClass))]
    [Display(Name = "Recall class")]
    public RecallClass? RecallClass { get; set; }

    [StringLength(20)]
    [Display(Name = "Product code")]
    public string? ProductCode { get; set; }

    [StringLength(300)]
    [Display(Name = "Firm")]
    public string? Firm { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Posted from")]
    public DateTime? PostedFrom { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Posted to")]
    public DateTime? PostedTo { get; set; }

    [EnumDataType(typeof(StatusFilter))]
    [Display(Name = "Recall status")]
    public StatusFilter Status { get; set; }

    [EnumDataType(typeof(SearchSort))]
    [Display(Name = "Sort by")]
    public SearchSort Sort { get; set; }

    /// <summary>True to use synonym expansion, typo tolerance and relevance ranking.</summary>
    [Display(Name = "Smart search")]
    public bool Smart { get; set; }

    [JsonIgnore]
    public int Page { get; set; } = 1;

    /// <summary>True when at least one keyword or filter is set (sorting and paging do not count).</summary>
    [JsonIgnore]
    public bool HasAnyCriteria =>
        !string.IsNullOrWhiteSpace(Q) || RecallClass.HasValue || !string.IsNullOrWhiteSpace(ProductCode)
        || !string.IsNullOrWhiteSpace(Firm) || PostedFrom.HasValue || PostedTo.HasValue || Status != StatusFilter.Any;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (PostedFrom.HasValue && PostedTo.HasValue && PostedFrom > PostedTo)
        {
            yield return new ValidationResult("The 'posted from' date must not be after the 'posted to' date.", new[] { nameof(PostedTo) });
        }
    }

    /// <summary>A copy of these criteria with a different keyword text.</summary>
    public SearchCriteria WithKeywords(string? keywords)
    {
        var copy = (SearchCriteria)MemberwiseClone();
        copy.Q = keywords;
        return copy;
    }

    /// <summary>Route values for building a link to this search; unset criteria are left out to keep URLs short.</summary>
    public Dictionary<string, string> ToRouteValues(int? page = null)
    {
        var values = new Dictionary<string, string>();
        AddIfSet(values, "q", Q?.Trim());
        AddIfSet(values, "recallClass", RecallClass.HasValue ? ((int)RecallClass.Value).ToString(CultureInfo.InvariantCulture) : null);
        AddIfSet(values, "productCode", ProductCode?.Trim());
        AddIfSet(values, "firm", Firm?.Trim());
        AddIfSet(values, "postedFrom", PostedFrom?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        AddIfSet(values, "postedTo", PostedTo?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        AddIfSet(values, "status", Status == StatusFilter.Any ? null : Status.ToString());
        AddIfSet(values, "sort", Sort == SearchSort.Relevance ? null : Sort.ToString());
        AddIfSet(values, "smart", Smart ? "true" : null);
        AddIfSet(values, "page", page is > 1 ? page.Value.ToString(CultureInfo.InvariantCulture) : null);
        return values;
    }

    /// <summary>A short human-readable summary such as "Keywords: valve; Class I; Ongoing".</summary>
    public string Describe()
    {
        var parts = new List<string>();
        if (!string.IsNullOrWhiteSpace(Q))
        {
            parts.Add("Keywords: " + Q.Trim());
        }

        if (RecallClass.HasValue)
        {
            parts.Add("Class " + RecallClass.Value.ToString().Replace("Class", string.Empty));
        }

        if (!string.IsNullOrWhiteSpace(ProductCode))
        {
            parts.Add("Product code: " + ProductCode.Trim());
        }

        if (!string.IsNullOrWhiteSpace(Firm))
        {
            parts.Add("Firm: " + Firm.Trim());
        }

        if (PostedFrom.HasValue)
        {
            parts.Add("Posted from " + PostedFrom.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        }

        if (PostedTo.HasValue)
        {
            parts.Add("Posted to " + PostedTo.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        }

        if (Status != StatusFilter.Any)
        {
            parts.Add(Status.ToString());
        }

        if (Smart)
        {
            parts.Add("Smart search");
        }

        return parts.Count == 0 ? "All notices" : string.Join("; ", parts);
    }

    private static void AddIfSet(Dictionary<string, string> values, string key, string? value)
    {
        if (!string.IsNullOrEmpty(value))
        {
            values[key] = value;
        }
    }
}
