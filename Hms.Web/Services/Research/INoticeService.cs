using Hms.Web.Models.ViewModels.Research;

namespace Hms.Web.Services.Research;

public interface INoticeService
{
    Task<NoticeDetailsViewModel?> GetDetailsAsync(int noticeId, string employeeId, CancellationToken cancellationToken = default);
}
