using Hms.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace Hms.Web.Services.Research.Smart;

/// <summary>
/// Holds the notice index for the whole application (register as a singleton). It is built lazily on first
/// use and rebuilt if the number of notices has changed, so smart search stays fast after the first request.
/// </summary>
public sealed class NoticeIndexCache
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private NoticeIndex? _index;

    public async Task<NoticeIndex> GetAsync(AppDbContext db, CancellationToken cancellationToken = default)
    {
        var count = await db.Notices.CountAsync(cancellationToken);
        var current = _index;
        if (current != null && current.Count == count)
        {
            return current;
        }

        await _gate.WaitAsync(cancellationToken);
        try
        {
            if (_index == null || _index.Count != count)
            {
                var notices = await db.Notices.AsNoTracking().ToListAsync(cancellationToken);
                _index = NoticeIndex.Build(notices);
            }

            return _index;
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <summary>Forces a rebuild on the next search, for example after an import.</summary>
    public void Invalidate() => _index = null;
}
