using Hms.Web.Auth;
using Hms.Web.Models.ViewModels.Collab;
using Hms.Web.Services.Collab;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hms.Web.Controllers;

/// <summary>The customer portal: the reviews shared with the signed-in customer, read-only, plus comments.</summary>
[Authorize(Policy = Policies.CustomerOnly)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class PortalController : Controller
{
    private readonly IPortalService _portal;
    private readonly ICommentService _comments;

    public PortalController(IPortalService portal, ICommentService comments)
    {
        _portal = portal;
        _comments = comments;
    }

    [HttpGet]
    public async Task<IActionResult> Index() => View(await _portal.ListAsync(User.RequireUserId()));

    [HttpGet("Portal/Review/{id:int}")]
    public async Task<IActionResult> Review(int id)
    {
        var model = await _portal.GetReviewAsync(id, User.RequireUserId());
        return model == null ? this.NotFoundPage() : View(model);
    }

    [HttpPost("Portal/Review/{id:int}/Comment")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddComment(int id, [Bind(Prefix = "NewComment")] CommentInputModel input)
    {
        var customerId = User.RequireUserId();
        if (!ModelState.IsValid)
        {
            return await ShowReviewWithErrorsAsync(id, customerId, input);
        }

        var result = await _comments.AddCustomerCommentAsync(id, customerId, input.NoticeId, input.Text);
        if (result.Outcome == CommentOutcome.NotFound)
        {
            return this.NotFoundPage();
        }

        if (!result.Succeeded)
        {
            ModelState.AddModelError("NewComment.Text", result.Error ?? "Your comment could not be saved.");
            return await ShowReviewWithErrorsAsync(id, customerId, input);
        }

        TempData["Success"] = "Your comment was added.";
        return RedirectToAction(nameof(Review), null, new { id }, "comments");
    }

    // Re-renders the review page with the validation messages and what the customer typed.
    private async Task<IActionResult> ShowReviewWithErrorsAsync(int id, string customerId, CommentInputModel input)
    {
        var model = await _portal.GetReviewAsync(id, customerId);
        if (model == null)
        {
            return this.NotFoundPage();
        }

        model.NewComment = input;
        return View(nameof(Review), model);
    }
}
