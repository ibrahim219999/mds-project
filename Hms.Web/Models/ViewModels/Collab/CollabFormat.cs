using Hms.Web.Models.Enums;

namespace Hms.Web.Models.ViewModels.Collab;

public static class CollabFormat
{
    public static string Utc(DateTime value) => value.ToString("dd MMM yyyy HH:mm") + " UTC";

    public static string Date(DateTime? value) => value?.ToString("dd MMM yyyy") ?? "n/a";

    public static string RelevanceBadge(RelevanceRating rating) => rating switch
    {
        RelevanceRating.High => "bg-danger",
        RelevanceRating.Medium => "bg-warning text-dark",
        RelevanceRating.Low => "bg-info text-dark",
        _ => "bg-secondary"
    };

    public static string RelevanceText(RelevanceRating rating) => rating switch
    {
        RelevanceRating.NotRated => "Not rated",
        _ => rating.ToString()
    };

    public static string ClassText(RecallClass recallClass) => recallClass switch
    {
        RecallClass.ClassI => "Class I (most serious)",
        RecallClass.ClassII => "Class II",
        _ => "Class III"
    };
}
