using Hms.Web.Auth;
using Hms.Web.Services.Collab;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hms.Web.Controllers;

/// <summary>Lets an employee share their review with customers and withdraw access again.</summary>
[Authorize(Policy = Policies.EmployeeOnly)]
public class ShareController : Controller
{
    private readonly IShareService _shares;

    public ShareController(IShareService shares) => _shares = shares;

    [HttpGet("Share/Manage/{reviewId:int}")]
    public async Task<IActionResult> Manage(int reviewId)
    {
        var model = await _shares.GetManageModelAsync(reviewId, User.RequireUserId());
        return model == null ? this.NotFoundPage() : View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int reviewId, string? customerId)
    {
        if (string.IsNullOrWhiteSpace(customerId))
        {
            TempData["Error"] = "Choose a customer to share with.";
            return RedirectToAction(nameof(Manage), new { reviewId });
        }

        var outcome = await _shares.ShareAsync(reviewId, customerId, User.RequireUserId());
        switch (outcome)
        {
            case ShareOutcome.ReviewNotFound:
                return this.NotFoundPage();
            case ShareOutcome.Shared:
                TempData["Success"] = "Review shared. The customer can now see it in their portal.";
                break;
            case ShareOutcome.AlreadyShared:
                TempData["Success"] = "That customer already has access.";
                break;
            case ShareOutcome.CustomerNotFound:
                TempData["Error"] = "That customer could not be found.";
                break;
            default:
                TempData["Error"] = "The review could not be shared. Please try again.";
                break;
        }

        return RedirectToAction(nameof(Manage), new { reviewId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Revoke(int reviewId, int shareId)
    {
        var outcome = await _shares.RevokeAsync(reviewId, shareId, User.RequireUserId());
        switch (outcome)
        {
            case RevokeOutcome.NotFound:
                return this.NotFoundPage();
            case RevokeOutcome.Revoked:
                TempData["Success"] = "Access withdrawn. The customer can no longer open this review.";
                break;
            case RevokeOutcome.AlreadyRevoked:
                TempData["Success"] = "That access was already withdrawn.";
                break;
            default:
                TempData["Error"] = "Access could not be withdrawn. Please try again.";
                break;
        }

        return RedirectToAction(nameof(Manage), new { reviewId });
    }
}
