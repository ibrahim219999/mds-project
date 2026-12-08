using Hms.Web.Auth;
using Hms.Web.Data;
using Hms.Web.Models;
using Hms.Web.Models.ViewModels.Collab;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Hms.Web.Services.Collab;

/// <summary>Creates customer accounts through Identity (so passwords are hashed and rules enforced) and lists them.</summary>
public class UserAdminService : IUserAdminService
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly AppDbContext _db;
    private readonly IAuditService _audit;
    private readonly TimeProvider _clock;

    public UserAdminService(UserManager<ApplicationUser> users, AppDbContext db, IAuditService audit, TimeProvider clock)
    {
        _users = users;
        _db = db;
        _audit = audit;
        _clock = clock;
    }

    public async Task<AccountResult> CreateCustomerAsync(NewCustomerRequest request, string? actorId)
    {
        var email = request.Email.Trim();
        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            DisplayName = request.DisplayName.Trim(),
            Organisation = request.Organisation.Trim()
        };

        var created = await _users.CreateAsync(user, request.Password);
        if (!created.Succeeded)
        {
            return Failure(created);
        }

        var roleResult = await _users.AddToRoleAsync(user, Roles.Customer);
        if (!roleResult.Succeeded)
        {
            await _users.DeleteAsync(user);
            return Failure(roleResult);
        }

        var action = actorId == null ? AuditActions.CustomerRegistered : AuditActions.CustomerCreated;
        await _audit.LogAsync(actorId ?? user.Id, action, null, "Customer account " + email);
        return new AccountResult(true, Array.Empty<string>(), user.Id);
    }

    public async Task<IReadOnlyList<CustomerListItem>> ListCustomersAsync()
    {
        var now = _clock.GetUtcNow();
        var customers = await _db.Customers().AsNoTracking()
            .OrderBy(u => u.Organisation).ThenBy(u => u.DisplayName)
            .ToListAsync();

        var shareCounts = await _db.Shares
            .Where(s => s.RevokedAt == null)
            .GroupBy(s => s.CustomerId)
            .Select(g => new { CustomerId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.CustomerId, x => x.Count);

        return customers
            .Select(u => new CustomerListItem(
                u.Id, u.DisplayName, u.Organisation, u.Email ?? string.Empty,
                shareCounts.GetValueOrDefault(u.Id),
                u.LockoutEnd.HasValue && u.LockoutEnd > now))
            .ToList();
    }

    // Duplicate-email errors are reworded so they do not echo Identity internals.
    private static AccountResult Failure(IdentityResult result)
    {
        var errors = result.Errors
            .Select(e => e.Code is "DuplicateUserName" or "DuplicateEmail"
                ? "An account with this email address already exists."
                : e.Description)
            .Distinct()
            .ToList();
        return new AccountResult(false, errors);
    }
}
