using Hms.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace Hms.Web.Services.Research.Smart;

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

    public void Invalidate() => _index = null;
}
