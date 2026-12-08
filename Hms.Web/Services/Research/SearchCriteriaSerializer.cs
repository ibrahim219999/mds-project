using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using Hms.Web.Models.ViewModels.Research;

namespace Hms.Web.Services.Research;

/// <summary>Converts search criteria to and from the JSON stored in SavedSearch.QueryJson.</summary>
public static class SearchCriteriaSerializer
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault,
        Converters = { new JsonStringEnumConverter() }
    };

    public static string Serialise(SearchCriteria criteria) => JsonSerializer.Serialize(criteria, Options);

    /// <summary>
    /// Reads criteria back. Stored data is not trusted: damaged JSON, unknown enum values or criteria that
    /// fail validation give null instead of an exception.
    /// </summary>
    public static SearchCriteria? TryDeserialise(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            var criteria = JsonSerializer.Deserialize<SearchCriteria>(json, Options);
            if (criteria == null)
            {
                return null;
            }

            var results = new List<ValidationResult>();
            return Validator.TryValidateObject(criteria, new ValidationContext(criteria), results, validateAllProperties: true)
                ? criteria
                : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
