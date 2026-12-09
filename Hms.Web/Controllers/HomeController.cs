using System.Diagnostics;
using Hms.Web.Auth;
using Hms.Web.Data;
using Hms.Web.Models;
using Hms.Web.Models.Enums;
using Hms.Web.Models.ViewModels.Home;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hms.Web.Controllers;

public class HomeController : Controller
{
    private const int RecentCount = 4;
    private readonly AppDbContext _db;

    public HomeController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var model = new HomeViewModel();
        var userId = User.GetUserId();

        if (User.IsEmployee() && userId != null)
        {
            model.NoticeCount = await _db.Notices.CountAsync(cancellationToken);
            model.ClassICount = await _db.Notices.CountAsync(n => n.RecallClass == RecallClass.ClassI, cancellationToken);
            model.OngoingCount = await _db.Notices.CountAsync(n => n.TerminationDate == null, cancellationToken);
            model.MyReviewCount = await _db.RiskReviews.CountAsync(r => r.CreatedById == userId, cancellationToken);

            model.Reviews = await _db.RiskReviews
                .Where(r => r.CreatedById == userId)
                .OrderByDescending(r => r.UpdatedAt)
                .Take(RecentCount)
                .Select(r => new HomeReviewItem(r.Id, r.Title, r.DeviceUnderReview, r.Status, r.UpdatedAt))
                .ToListAsync(cancellationToken);
        }
        else if (User.IsCustomer() && userId != null)
        {
            var shares = _db.Shares.Where(s => s.CustomerId == userId && s.RevokedAt == null);
            model.SharedWithMeCount = await shares.CountAsync(cancellationToken);

            model.Reviews = await shares
                .OrderByDescending(s => s.SharedAt)
                .Take(RecentCount)
                .Select(s => new HomeReviewItem(s.ReviewId, s.Review!.Title, s.Review.DeviceUnderReview, s.Review.Status, s.SharedAt))
                .ToListAsync(cancellationToken);
        }

        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
