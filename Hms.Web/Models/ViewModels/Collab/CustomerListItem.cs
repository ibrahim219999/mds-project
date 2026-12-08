namespace Hms.Web.Models.ViewModels.Collab;

/// <summary>One row of the employee's customer account list.</summary>
public record CustomerListItem(string Id, string DisplayName, string Organisation, string Email, int ActiveShares, bool IsLockedOut);
