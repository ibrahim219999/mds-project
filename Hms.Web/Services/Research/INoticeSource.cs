using Hms.Web.Models;

namespace Hms.Web.Services.Research;

/// <summary>Where notices come from. The real implementation reads the FDA Excel file; tests can supply their own.</summary>
public interface INoticeSource
{
    /// <summary>Reads every usable notice. Throws <see cref="InvalidDataException"/> if the file is not in the expected shape.</summary>
    NoticeReadResult Read();
}

/// <summary>Notices parsed from a source, plus how many data rows were looked at and how many could not be used.</summary>
public record NoticeReadResult(IReadOnlyList<Notice> Notices, int RowsRead, int InvalidRows);
