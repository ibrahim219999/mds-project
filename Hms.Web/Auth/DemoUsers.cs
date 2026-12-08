namespace Hms.Web.Auth;

public record DemoUser(string Key, string Id, string Email, string DisplayName, string Organisation, string Role);

/// <summary>Fixed demo accounts (stable IDs) so both branches can seed and test against the same people.</summary>
public static class DemoUsers
{
    /// <summary>Development-only password shared by all demo accounts.</summary>
    public const string Password = "Passw0rd!";

    public static readonly DemoUser Employee = new("employee", "emp-0001", "employee@andtr.test", "Erin Employee", "ANDtr", Roles.Employee);
    public static readonly DemoUser Customer1 = new("customer1", "cust-0001", "customer1@acme-hospital.test", "Chris Customer", "Acme Hospital", Roles.Customer);
    public static readonly DemoUser Customer2 = new("customer2", "cust-0002", "customer2@zenmed.test", "Casey Customer", "ZenMed Clinics", Roles.Customer);

    public static readonly IReadOnlyList<DemoUser> All = new[] { Employee, Customer1, Customer2 };

    public static DemoUser? FindByKey(string? key) =>
        All.FirstOrDefault(u => string.Equals(u.Key, key, StringComparison.OrdinalIgnoreCase));
}
