namespace Hms.Web.Models.ViewModels.Research;

/// <summary>Filter on whether a recall is still open.</summary>
public enum StatusFilter
{
    Any = 0,
    Ongoing = 1,
    Terminated = 2
}

/// <summary>Result ordering. Relevance only differs from Newest in smart search.</summary>
public enum SearchSort
{
    Relevance = 0,
    Newest = 1,
    Oldest = 2,
    MostSerious = 3,
    Firm = 4
}
