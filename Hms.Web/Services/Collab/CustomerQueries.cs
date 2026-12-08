using Hms.Web.Auth;
using Hms.Web.Data;
using Hms.Web.Models;

namespace Hms.Web.Services.Collab;

/// <summary>Shared query for "users in the Customer role", used by sharing and by the account list.</summary>
internal static class CustomerQueries
{
    public static IQueryable<ApplicationUser> Customers(this AppDbContext db) =>
        from user in db.Users
        join link in db.UserRoles on user.Id equals link.UserId
        join role in db.Roles on link.RoleId equals role.Id
        where role.Name == Roles.Customer
        select user;
}
