using Hms.Web.Auth;
using Hms.Web.Models.ViewModels.Collab;
using Hms.Web.Services.Collab;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hms.Web.Controllers;

/// <summary>The employee's view of customer comments: unread counts, replies and mark as read.</summary>
[Authorize(Policy = Policies.EmployeeOnly)]
public class FeedbackController : Controller
{
    private readonly IFeedbackService _feedback;
    private readonly ICommentService _comments;

    public FeedbackController(IFeedbackService feedback, ICommentService comments)
    {
        _feedback = feedback;
        _comments = comments;
    }

    [HttpGet]
    public async Task<IActionResult> Index() => View(await _feedback.GetOverviewAsync(User.RequireUserId()));

    [HttpGet("Feedback/Review/{reviewId:int}")]
    public async Task<IActionResult> Review(int reviewId)
    {
        var model = await _feedback.GetReviewAsync(reviewId, User.RequireUserId());
        return model == null ? this.NotFoundPage() : View(model);
    }

    [HttpPost("Feedback/Review/{reviewId:int}/Reply")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reply(int reviewId, [Bind(Prefix = "Reply")] CommentInputModel input)
    {
        var employeeId = User.RequireUserId();
        if (!ModelState.IsValid)
        {
            return await ShowReviewWithErrorsAsync(reviewId, employeeId, input);
        }

        var result = await _comments.AddEmployeeReplyAsync(reviewId, employeeId, input.NoticeId, input.Text);
        if (result.Outcome == CommentOutcome.NotFound)
        {
            return this.NotFoundPage();
        }

        if (!result.Succeeded)
        {
            ModelState.AddModelError("Reply.Text", result.Error ?? "Your reply could not be saved.");
            return await ShowReviewWithErrorsAsync(reviewId, employeeId, input);
        }

        TempData["Success"] = "Reply added.";
        return RedirectToAction(nameof(Review), new { reviewId });
    }

    [HttpPost("Feedback/Review/{reviewId:int}/MarkRead")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkRead(int reviewId, int? commentId)
    {
        var marked = await _comments.MarkReadAsync(reviewId, User.RequireUserId(), commentId);
        if (marked == null)
        {
            return this.NotFoundPage();
        }

        TempData["Success"] = marked == 0 ? "Nothing to mark: everything was already read." : $"Marked {marked} comment(s) as read.";
        return RedirectToAction(nameof(Review), new { reviewId });
    }

    // Re-renders the feedback page with the validation messages and what the employee typed.
    private async Task<IActionResult> ShowReviewWithErrorsAsync(int reviewId, string employeeId, CommentInputModel input)
    {
        var model = await _feedback.GetReviewAsync(reviewId, employeeId);
        if (model == null)
        {
            return this.NotFoundPage();
        }

        model.Reply = input;
        return View(nameof(Review), model);
    }
}
