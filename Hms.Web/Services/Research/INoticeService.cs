using Hms.Web.Models.ViewModels.Research;

namespace Hms.Web.Services.Research;

/// <summary>Loads a single notice for the details page (user story US3).</summary>
public interface INoticeService
{
    /// <summary>Returns null if the notice does not exist. Reviews listed are only the given employee's own.</summary>
    Task<NoticeDetailsViewModel?> GetDetailsAsync(int noticeId, string employeeId, CancellationToken cancellationToken = default);
}
