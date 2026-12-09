using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using Hms.Web.Models.ViewModels.Research;

namespace Hms.Web.Services.Research;

public static class SearchCriteriaSerializer
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault,
        Converters = { new JsonStringEnumConverter() }
    };

    public static string Serialise(SearchCriteria criteria) => JsonSerializer.Serialize(criteria, Options);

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
