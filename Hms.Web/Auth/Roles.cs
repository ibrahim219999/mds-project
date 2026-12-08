namespace Hms.Web.Auth;

/// <summary>Role names shared by DevAuth and ASP.NET Core Identity. Do not rename after the Day-0 freeze.</summary>
public static class Roles
{
    public const string Employee = "Employee";
    public const string Customer = "Customer";
}

/// <summary>Authorisation policy names. Use these in [Authorize(Policy = ...)].</summary>
public static class Policies
{
    public const string EmployeeOnly = "EmployeeOnly";
    public const string CustomerOnly = "CustomerOnly";
}
