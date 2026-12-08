using Hms.Web.Data;
using Hms.Web.Models;
using Hms.Web.Models.ViewModels.Research;
using Microsoft.EntityFrameworkCore;

namespace Hms.Web.Services.Research;

/// <summary>Database-backed saved searches. Every method is limited to the given owner.</summary>
public class SavedSearchService : ISavedSearchService
{
    public const int MaxNameLength = 100;
    public const int MaxPerEmployee = 50;

    private readonly AppDbContext _db;
    private readonly ILogger<SavedSearchService> _logger;

    public SavedSearchService(AppDbContext db, ILogger<SavedSearchService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<IReadOnlyList<SavedSearchListItem>> ListAsync(string ownerId, CancellationToken cancellationToken = default)
    {
        var rows = await _db.SavedSearches.AsNoTracking()
            .Where(s => s.OwnerId == ownerId)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync(cancellationToken);

        return rows.Select(row =>
        {
            var criteria = SearchCriteriaSerializer.TryDeserialise(row.QueryJson);
            return new SavedSearchListItem
            {
                Id = row.Id,
                Name = row.Name,
                CreatedAt = row.CreatedAt,
                IsReadable = criteria != null,
                Summary = criteria?.Describe() ?? "This saved search could not be read."
            };
        }).ToList();
    }

    public async Task<OperationResult> SaveAsync(string ownerId, string name, SearchCriteria criteria, CancellationToken cancellationToken = default)
    {
        var trimmed = (name ?? string.Empty).Trim();
        if (trimmed.Length == 0)
        {
            return OperationResult.Invalid("Please name the saved search.");
        }

        if (trimmed.Length > MaxNameLength)
        {
            return OperationResult.Invalid($"The name can be at most {MaxNameLength} characters.");
        }

        if (!criteria.HasAnyCriteria)
        {
            return OperationResult.Invalid("Enter a keyword or choose a filter before saving a search.");
        }

        if (await _db.SavedSearches.CountAsync(s => s.OwnerId == ownerId, cancellationToken) >= MaxPerEmployee)
        {
            return OperationResult.Invalid($"You can keep at most {MaxPerEmployee} saved searches. Delete one first.");
        }

        var saved = new SavedSearch { OwnerId = ownerId, Name = trimmed, QueryJson = SearchCriteriaSerializer.Serialise(criteria) };
        _db.SavedSearches.Add(saved);

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
            return OperationResult.Success("Search saved.", saved.Id);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Saving a search failed.");
            return OperationResult.Failed("The search could not be saved. Please try again.");
        }
    }

    public async Task<SavedSearchRun?> GetAsync(int id, string ownerId, CancellationToken cancellationToken = default)
    {
        var row = await _db.SavedSearches.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id && s.OwnerId == ownerId, cancellationToken);

        return row == null ? null : new SavedSearchRun(row.Id, row.Name, SearchCriteriaSerializer.TryDeserialise(row.QueryJson));
    }

    public async Task<OperationResult> DeleteAsync(int id, string ownerId, CancellationToken cancellationToken = default)
    {
        var row = await _db.SavedSearches.FirstOrDefaultAsync(s => s.Id == id && s.OwnerId == ownerId, cancellationToken);
        if (row == null)
        {
            return OperationResult.NotFound();
        }

        _db.SavedSearches.Remove(row);
        try
        {
            await _db.SaveChangesAsync(cancellationToken);
            return OperationResult.Success("Saved search deleted.");
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Deleting a saved search failed.");
            return OperationResult.Failed("The saved search could not be deleted. Please try again.");
        }
    }
}
