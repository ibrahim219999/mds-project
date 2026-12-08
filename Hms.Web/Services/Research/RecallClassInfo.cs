using Hms.Web.Models.Enums;

namespace Hms.Web.Services.Research;

/// <summary>Plain-English wording and badge colours for the FDA recall classes.</summary>
public static class RecallClassInfo
{
    public static string Label(RecallClass recallClass) => recallClass switch
    {
        RecallClass.ClassI => "Class I",
        RecallClass.ClassII => "Class II",
        RecallClass.ClassIII => "Class III",
        _ => "Unknown"
    };

    public static string Severity(RecallClass recallClass) => recallClass switch
    {
        RecallClass.ClassI => "Most serious",
        RecallClass.ClassII => "Moderate",
        RecallClass.ClassIII => "Least serious",
        _ => "Unknown"
    };

    public static string Explanation(RecallClass recallClass) => recallClass switch
    {
        RecallClass.ClassI =>
            "A reasonable probability that using or being exposed to the product will cause serious adverse health consequences or death.",
        RecallClass.ClassII =>
            "Using or being exposed to the product may cause temporary or medically reversible adverse health consequences, "
            + "or the chance of serious harm is remote.",
        RecallClass.ClassIII =>
            "Using or being exposed to the product is not likely to cause adverse health consequences.",
        _ => "The recall class is not known."
    };

    /// <summary>Bootstrap background class for the badge.</summary>
    public static string BadgeCss(RecallClass recallClass) => recallClass switch
    {
        RecallClass.ClassI => "text-bg-danger",
        RecallClass.ClassII => "text-bg-warning",
        RecallClass.ClassIII => "text-bg-info",
        _ => "text-bg-secondary"
    };
}
