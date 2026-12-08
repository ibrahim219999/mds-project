using Hms.Web.Models;
using Hms.Web.Models.ViewModels.Collab;

namespace Hms.Web.Services.Collab;

/// <summary>Turns comment and notice entities into the display models shared by the portal and feedback pages.</summary>
internal static class CommentMapper
{
    public static string NoticeLabel(Notice notice) => $"{notice.RecallNumber} - {notice.TradeName}";

    /// <summary>Maps comments (author must be loaded) in time order. IsMine marks the viewer's own comments.</summary>
    public static IReadOnlyList<CommentItem> ToItems(IEnumerable<Comment> comments, string viewerId, IReadOnlyDictionary<int, string> noticeLabels) =>
        comments
            .OrderBy(c => c.CreatedAt).ThenBy(c => c.Id)
            .Select(c => new CommentItem(
                c.Id,
                c.Author?.DisplayName ?? "Unknown user",
                c.Author?.Organisation ?? string.Empty,
                c.AuthorRole,
                c.Text,
                c.CreatedAt,
                c.NoticeId,
                c.NoticeId.HasValue && noticeLabels.TryGetValue(c.NoticeId.Value, out var label) ? label : null,
                c.IsRead,
                c.AuthorId == viewerId))
            .ToList();
}
