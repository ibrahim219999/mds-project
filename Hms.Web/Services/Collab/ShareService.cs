using Hms.Web.Data;
using Hms.Web.Models;
using Hms.Web.Models.Enums;
using Hms.Web.Models.ViewModels.Collab;
using Microsoft.EntityFrameworkCore;

namespace Hms.Web.Services.Collab;

/// <summary>
/// Sharing rules. Re-sharing an active share does nothing; re-sharing after a revoke adds a new Share row so
/// the history of grants stays intact. The first active share moves a Draft review to Shared, and revoking the
/// last active share moves a Shared review back to Draft. A Closed review is never changed.
/// </summary>
public class ShareService : IShareService
{
    // Serialises check-then-insert so a double click cannot create two active shares in this process.
    private static readonly SemaphoreSlim Gate = new(1, 1);

    private readonly AppDbContext _db;
    private readonly IAuditService _audit;
    private readonly TimeProvider _clock;
    private readonly ILogger<ShareService> _logger;

    public ShareService(AppDbContext db, IAuditService audit, TimeProvider clock, ILogger<ShareService> logger)
    {
        _db = db;
        _audit = audit;
        _clock = clock;
        _logger = logger;
    }

    public async Task<ShareOutcome> ShareAsync(int reviewId, string customerId, string sharedById)
    {
        await Gate.WaitAsync();
        try
        {
            var review = await _db.RiskReviews.FirstOrDefaultAsync(r => r.Id == reviewId && r.CreatedById == sharedById);
            if (review == null)
            {
                return ShareOutcome.ReviewNotFound;
            }

            var customer = await _db.Customers().FirstOrDefaultAsync(u => u.Id == customerId);
            if (customer == null)
            {
                return ShareOutcome.CustomerNotFound;
            }

            var alreadyShared = await _db.Shares.AnyAsync(s =>
                s.ReviewId == reviewId && s.CustomerId == customerId && s.RevokedAt == null);
            if (alreadyShared)
            {
                return ShareOutcome.AlreadyShared;
            }

            var now = _clock.GetUtcNow().UtcDateTime;
            _db.Shares.Add(new Share { ReviewId = reviewId, CustomerId = customerId, SharedById = sharedById, SharedAt = now });

            if (review.Status == ReviewStatus.Draft)
            {
                review.Status = ReviewStatus.Shared;
                review.UpdatedAt = now;
            }

            _audit.Record(sharedById, AuditActions.ShareCreated, reviewId, "Shared with " + customer.Email);
            await _db.SaveChangesAsync();
            return ShareOutcome.Shared;
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Could not share review {ReviewId} with {CustomerId}", reviewId, customerId);
            _db.ChangeTracker.Clear();
            return ShareOutcome.Failed;
        }
        finally
        {
            Gate.Release();
        }
    }

    public async Task<RevokeOutcome> RevokeAsync(int reviewId, int shareId, string revokedById)
    {
        await Gate.WaitAsync();
        try
        {
            var review = await _db.RiskReviews.FirstOrDefaultAsync(r => r.Id == reviewId && r.CreatedById == revokedById);
            if (review == null)
            {
                return RevokeOutcome.NotFound;
            }

            var share = await _db.Shares.Include(s => s.Customer)
                .FirstOrDefaultAsync(s => s.Id == shareId && s.ReviewId == reviewId);
            if (share == null)
            {
                return RevokeOutcome.NotFound;
            }

            if (!share.IsActive)
            {
                return RevokeOutcome.AlreadyRevoked;
            }

            var now = _clock.GetUtcNow().UtcDateTime;
            var activeForCustomer = await _db.Shares
                .Where(s => s.ReviewId == reviewId && s.CustomerId == share.CustomerId && s.RevokedAt == null)
                .ToListAsync();
            foreach (var row in activeForCustomer)
            {
                row.RevokedAt = now;
            }

            var othersActive = await _db.Shares.AnyAsync(s =>
                s.ReviewId == reviewId && s.CustomerId != share.CustomerId && s.RevokedAt == null);
            if (!othersActive && review.Status == ReviewStatus.Shared)
            {
                review.Status = ReviewStatus.Draft;
                review.UpdatedAt = now;
            }

            _audit.Record(revokedById, AuditActions.ShareRevoked, reviewId, "Access withdrawn from " + share.Customer?.Email);
            await _db.SaveChangesAsync();
            return RevokeOutcome.Revoked;
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Could not revoke share {ShareId} of review {ReviewId}", shareId, reviewId);
            _db.ChangeTracker.Clear();
            return RevokeOutcome.Failed;
        }
        finally
        {
            Gate.Release();
        }
    }

    public async Task<ShareManageViewModel?> GetManageModelAsync(int reviewId, string employeeId)
    {
        var review = await _db.RiskReviews.AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == reviewId && r.CreatedById == employeeId);
        if (review == null)
        {
            return null;
        }

        var shares = await _db.Shares.AsNoTracking().Include(s => s.Customer)
            .Where(s => s.ReviewId == reviewId)
            .OrderByDescending(s => s.SharedAt).ThenByDescending(s => s.Id)
            .ToListAsync();

        var rows = shares.Select(s => new ShareRow(
            s.Id,
            s.Customer?.DisplayName ?? "Unknown",
            s.Customer?.Organisation ?? string.Empty,
            s.Customer?.Email ?? string.Empty,
            s.SharedAt,
            s.RevokedAt)).ToList();

        var activeCustomerIds = shares.Where(s => s.IsActive).Select(s => s.CustomerId).ToHashSet();
        var customers = await _db.Customers().AsNoTracking().OrderBy(u => u.DisplayName).ToListAsync();
        var available = customers
            .Where(u => !activeCustomerIds.Contains(u.Id))
            .Select(u => new CustomerOption(u.Id, $"{u.DisplayName} ({u.Organisation})"))
            .ToList();

        return new ShareManageViewModel
        {
            ReviewId = review.Id,
            Title = review.Title,
            Device = review.DeviceUnderReview,
            Status = review.Status.ToString(),
            ActiveShares = rows.Where(r => r.RevokedAt == null).ToList(),
            RevokedShares = rows.Where(r => r.RevokedAt != null).ToList(),
            AvailableCustomers = available
        };
    }
}
