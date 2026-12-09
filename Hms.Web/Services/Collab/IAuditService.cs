using Hms.Web.Models.ViewModels.Collab;

namespace Hms.Web.Services.Collab;

public interface IAuditService
{
    void Record(string? userId, string action, int? reviewId, string details);

    Task LogAsync(string? userId, string action, int? reviewId, string details);

    Task<AuditPageViewModel> GetPageAsync(string employeeId, int? reviewId, int page, int pageSize = 20);
}
