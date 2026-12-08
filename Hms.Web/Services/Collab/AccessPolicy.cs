using Hms.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace Hms.Web.Services.Collab;

/// <summary>Database-backed implementation of the access rules.</summary>
public class AccessPolicy : IAccessPolicy
{
    private readonly AppDbContext _db;

    public AccessPolicy(AppDbContext db) => _db = db;

    public async Task<bool> CanCustomerViewAsync(int reviewId, string? customerId)
    {
        if (string.IsNullOrEmpty(customerId))
        {
            return false;
        }

        return await _db.Shares.AnyAsync(s =>
            s.ReviewId == reviewId && s.CustomerId == customerId && s.RevokedAt == null);
    }

    public async Task<bool> IsReviewOwnerAsync(int reviewId, string? employeeId)
    {
        if (string.IsNullOrEmpty(employeeId))
        {
            return false;
        }

        return await _db.RiskReviews.AnyAsync(r => r.Id == reviewId && r.CreatedById == employeeId);
    }
}
