using Hms.Web.Models.ViewModels.Research;

namespace Hms.Web.Services.Research;

/// <summary>Stores, lists, re-runs and deletes an employee's saved searches (part of user story US2).</summary>
public interface ISavedSearchService
{
    Task<IReadOnlyList<SavedSearchListItem>> ListAsync(string ownerId, CancellationToken cancellationToken = default);

    Task<OperationResult> SaveAsync(string ownerId, string name, SearchCriteria criteria, CancellationToken cancellationToken = default);

    /// <summary>Returns null if the saved search does not exist or belongs to someone else.</summary>
    Task<SavedSearchRun?> GetAsync(int id, string ownerId, CancellationToken cancellationToken = default);

    Task<OperationResult> DeleteAsync(int id, string ownerId, CancellationToken cancellationToken = default);
}
