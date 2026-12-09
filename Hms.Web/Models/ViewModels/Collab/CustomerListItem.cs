namespace Hms.Web.Models.ViewModels.Collab;

public record CustomerListItem(string Id, string DisplayName, string Organisation, string Email, int ActiveShares, bool IsLockedOut);
