using Hms.Web.Models;

namespace Hms.Web.Services.Collab;

public enum CommentOutcome
{
    Added,
    Invalid,
    NotFound,
    Failed
}

public record CommentResult(CommentOutcome Outcome, string? Error = null, Comment? Comment = null)
{
    public bool Succeeded => Outcome == CommentOutcome.Added;
}

public interface ICommentService
{
    Task<CommentResult> AddCustomerCommentAsync(int reviewId, string customerId, int? noticeId, string? text);

    Task<CommentResult> AddEmployeeReplyAsync(int reviewId, string employeeId, int? noticeId, string? text);

    Task<int> CountUnreadAsync(string employeeId);

    Task<int?> MarkReadAsync(int reviewId, string employeeId, int? commentId);
}
