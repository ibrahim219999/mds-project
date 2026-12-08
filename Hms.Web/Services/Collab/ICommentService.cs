using Hms.Web.Models;

namespace Hms.Web.Services.Collab;

/// <summary>Result of an attempt to add a comment.</summary>
public enum CommentOutcome
{
    Added,
    Invalid,
    NotFound,
    Failed
}

/// <summary>Outcome of adding a comment, with a user-facing message when it was not added.</summary>
public record CommentResult(CommentOutcome Outcome, string? Error = null, Comment? Comment = null)
{
    public bool Succeeded => Outcome == CommentOutcome.Added;
}

/// <summary>Customer comments, employee replies and the employee's unread tracking.</summary>
public interface ICommentService
{
    /// <summary>Adds a customer comment. NotFound when the customer has no active share of the review.</summary>
    Task<CommentResult> AddCustomerCommentAsync(int reviewId, string customerId, int? noticeId, string? text);

    /// <summary>Adds an employee reply. NotFound when the employee did not create the review.</summary>
    Task<CommentResult> AddEmployeeReplyAsync(int reviewId, string employeeId, int? noticeId, string? text);

    /// <summary>Unread customer comments across all of the employee's reviews.</summary>
    Task<int> CountUnreadAsync(string employeeId);

    /// <summary>Marks one comment (or all comments of the review when commentId is null) as read. Null when the review is not the employee's.</summary>
    Task<int?> MarkReadAsync(int reviewId, string employeeId, int? commentId);
}
