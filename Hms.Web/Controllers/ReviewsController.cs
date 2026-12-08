using Hms.Web.Auth;
using Hms.Web.Models.Enums;
using Hms.Web.Models.ViewModels.Research;
using Hms.Web.Services.Research;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hms.Web.Controllers;

/// <summary>
/// Risk reviews: list, create, edit, delete, and the review workspace (notices, ratings, comments, findings, status).
/// Every action works only on the signed-in employee's own reviews; other ids give a 404.
/// </summary>
[Authorize(Policy = Policies.EmployeeOnly)]
public class ReviewsController : Controller
{
    private const string ReviewNotFound = "That review does not exist or is not yours.";

    private readonly IReviewService _reviews;

    public ReviewsController(IReviewService reviews)
    {
        _reviews = reviews;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await _reviews.ListAsync(User.RequireUserId(), cancellationToken));

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var review = await _reviews.GetDetailsAsync(id, User.RequireUserId(), cancellationToken);
        return review == null ? this.NotFoundPage(ReviewNotFound) : View(review);
    }

    [HttpGet]
    public IActionResult Create() => View(new ReviewInput());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ReviewInput input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(input);
        }

        var result = await _reviews.CreateAsync(User.RequireUserId(), input, cancellationToken);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            return View(input);
        }

        TempData["Success"] = "Review created. Add notices from the search page.";
        return RedirectToAction(nameof(Details), new { id = result.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var input = await _reviews.GetInputAsync(id, User.RequireUserId(), cancellationToken);
        if (input == null)
        {
            return this.NotFoundPage(ReviewNotFound);
        }

        ViewData["ReviewId"] = id;
        return View(input);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ReviewInput input, CancellationToken cancellationToken)
    {
        ViewData["ReviewId"] = id;
        if (!ModelState.IsValid)
        {
            return View(input);
        }

        var result = await _reviews.UpdateAsync(id, User.RequireUserId(), input, cancellationToken);
        if (result.Status == OperationStatus.NotFound)
        {
            return this.NotFoundPage(ReviewNotFound);
        }

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            return View(input);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var review = await _reviews.GetDetailsAsync(id, User.RequireUserId(), cancellationToken);
        return review == null ? this.NotFoundPage(ReviewNotFound) : View(review);
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        var result = await _reviews.DeleteAsync(id, User.RequireUserId(), cancellationToken);
        if (result.Status == OperationStatus.NotFound)
        {
            return this.NotFoundPage(ReviewNotFound);
        }

        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return result.Succeeded ? RedirectToAction(nameof(Index)) : RedirectToAction(nameof(Details), new { id });
    }

    /// <summary>Adds the ticked notices (from the search results or one notice page) to a chosen review.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddNotices(AddNoticesInput input, CancellationToken cancellationToken)
    {
        var fallback = SafeReturnUrl(input.ReturnUrl);
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Please choose a review to add the notices to.";
            return Redirect(fallback);
        }

        var result = await _reviews.AddNoticesAsync(input.ReviewId, User.RequireUserId(), input.NoticeIds, cancellationToken);
        if (result.Status == OperationStatus.NotFound)
        {
            return this.NotFoundPage(ReviewNotFound);
        }

        if (!result.Succeeded)
        {
            TempData["Error"] = result.Message;
            return Redirect(fallback);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Details), new { id = input.ReviewId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveNotice(int id, int noticeId, CancellationToken cancellationToken) =>
        Respond(await _reviews.RemoveNoticeAsync(id, User.RequireUserId(), noticeId, cancellationToken), id);

    /// <summary>Saves the relevance rating and comment of one notice in the review.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateNotice(int id, int noticeId, ReviewNoticeInput input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = FirstError();
            return RedirectToAction(nameof(Details), new { id });
        }

        return Respond(await _reviews.UpdateNoticeAsync(id, User.RequireUserId(), noticeId, input, cancellationToken), id);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveFindings(int id, FindingsInput input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = FirstError();
            return RedirectToAction(nameof(Details), new { id });
        }

        return Respond(await _reviews.SaveFindingsAsync(id, User.RequireUserId(), input.Findings, cancellationToken), id);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetStatus(int id, ReviewStatus status, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Please choose Draft or Closed.";
            return RedirectToAction(nameof(Details), new { id });
        }

        return Respond(await _reviews.SetStatusAsync(id, User.RequireUserId(), status, cancellationToken), id);
    }

    /// <summary>Shows the result as a message on the review page; a missing or foreign review is a 404.</summary>
    private IActionResult Respond(OperationResult result, int reviewId)
    {
        if (result.Status == OperationStatus.NotFound)
        {
            return this.NotFoundPage(ReviewNotFound);
        }

        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Details), new { id = reviewId });
    }

    private string FirstError() =>
        ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault(m => m.Length > 0)
        ?? "Please check what you entered.";

    /// <summary>Only local URLs are accepted as a return address, so the form cannot be used to redirect off-site.</summary>
    private string SafeReturnUrl(string? returnUrl) =>
        !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : Url.Action("Index", "Search") ?? "/Search";
}
