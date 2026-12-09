using Hms.Web.Models.ViewModels.Research;

namespace Hms.Web.Services.Research;

public interface ISavedSearchService
{
    Task<IReadOnlyList<SavedSearchListItem>> ListAsync(string ownerId, CancellationToken cancellationToken = default);

    Task<OperationResult> SaveAsync(string ownerId, string name, SearchCriteria criteria, CancellationToken cancellationToken = default);

    Task<SavedSearchRun?> GetAsync(int id, string ownerId, CancellationToken cancellationToken = default);

    Task<OperationResult> DeleteAsync(int id, string ownerId, CancellationToken cancellationToken = default);
}
