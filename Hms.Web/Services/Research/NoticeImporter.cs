using Hms.Web.Data;
using Hms.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace Hms.Web.Services.Research;

/// <summary>Reads notices from a source and stores the new ones, skipping recall numbers that already exist.</summary>
public class NoticeImporter
{
    private readonly AppDbContext _db;
    private readonly INoticeSource _source;
    private readonly ILogger<NoticeImporter> _logger;

    public NoticeImporter(AppDbContext db, INoticeSource source, ILogger<NoticeImporter> logger)
    {
        _db = db;
        _source = source;
        _logger = logger;
    }

    public async Task<ImportSummary> ImportAsync(CancellationToken cancellationToken = default)
    {
        var read = _source.Read();

        var known = new HashSet<string>(
            await _db.Notices.AsNoTracking().Select(n => n.RecallNumber).ToListAsync(cancellationToken),
            StringComparer.OrdinalIgnoreCase);

        var toAdd = new List<Notice>();
        var duplicates = 0;
        foreach (var notice in read.Notices)
        {
            if (known.Add(notice.RecallNumber))
            {
                toAdd.Add(notice);
            }
            else
            {
                duplicates++;
            }
        }

        _db.Notices.AddRange(toAdd);
        await _db.SaveChangesAsync(cancellationToken);

        var summary = new ImportSummary(read.RowsRead, toAdd.Count, duplicates, read.InvalidRows);
        _logger.LogInformation("Notice import finished: {Summary}", summary);
        return summary;
    }
}
