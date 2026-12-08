namespace Hms.Web.Models.ViewModels.Collab;

/// <summary>Everything the "manage sharing" page needs for one review.</summary>
public class ShareManageViewModel
{
    public int ReviewId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Device { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public IReadOnlyList<ShareRow> ActiveShares { get; set; } = Array.Empty<ShareRow>();
    public IReadOnlyList<ShareRow> RevokedShares { get; set; } = Array.Empty<ShareRow>();
    public IReadOnlyList<CustomerOption> AvailableCustomers { get; set; } = Array.Empty<CustomerOption>();
}

/// <summary>One share (active or revoked) shown in the manage page tables.</summary>
public record ShareRow(int ShareId, string CustomerName, string Organisation, string Email, DateTime SharedAt, DateTime? RevokedAt);

/// <summary>A customer who can still be offered the review.</summary>
public record CustomerOption(string Id, string Label);
