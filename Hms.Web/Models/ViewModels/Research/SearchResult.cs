namespace Hms.Web.Models.ViewModels.Research;

/// <summary>A page of search hits, with notes explaining anything the smart search changed.</summary>
public class SearchResult : PagedResult<NoticeListItem>
{
    public bool IsSmart { get; init; }

    /// <summary>True when no notice matched every term, so notices matching some terms are shown.</summary>
    public bool IsRelaxed { get; init; }

    /// <summary>Plain-English notes such as "Corrected 'pacemakr' to 'pacemaker'".</summary>
    public IReadOnlyList<string> Notes { get; init; } = Array.Empty<string>();
}
