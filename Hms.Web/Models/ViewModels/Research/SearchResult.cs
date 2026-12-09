namespace Hms.Web.Models.ViewModels.Research;

public class SearchResult : PagedResult<NoticeListItem>
{
    public bool IsSmart { get; init; }

    public bool IsRelaxed { get; init; }

    public IReadOnlyList<string> Notes { get; init; } = Array.Empty<string>();
}
