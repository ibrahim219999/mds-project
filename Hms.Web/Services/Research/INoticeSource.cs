using Hms.Web.Models;

namespace Hms.Web.Services.Research;

public interface INoticeSource
{
    NoticeReadResult Read();
}

public record NoticeReadResult(IReadOnlyList<Notice> Notices, int RowsRead, int InvalidRows);
