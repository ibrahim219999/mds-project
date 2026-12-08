using Hms.Web.Models.ViewModels.Collab;

namespace Hms.Web.Services.Collab;

/// <summary>Writes and reads the audit trail of security-relevant actions.</summary>
public interface IAuditService
{
    /// <summary>Stages an entry on the current context; it is saved together with the caller's own changes.</summary>
    void Record(string? userId, string action, int? reviewId, string details);

    /// <summary>Stages an entry and saves it immediately (for actions with no other changes, such as a view).</summary>
    Task LogAsync(string? userId, string action, int? reviewId, string details);

    /// <summary>One page of entries the employee may see: their own reviews and their own actions.</summary>
    Task<AuditPageViewModel> GetPageAsync(string employeeId, int? reviewId, int page, int pageSize = 20);
}
