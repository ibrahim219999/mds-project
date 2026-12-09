using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.Json.Serialization;
using Hms.Web.Models.Enums;

namespace Hms.Web.Models.ViewModels.Research;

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

    [Display(Name = "Smart search")]
    public bool Smart { get; set; }

    [JsonIgnore]
    public int Page { get; set; } = 1;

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

    public SearchCriteria WithKeywords(string? keywords)
    {
        var copy = (SearchCriteria)MemberwiseClone();
        copy.Q = keywords;
        return copy;
    }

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
