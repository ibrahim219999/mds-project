using System.Data.Common;
using Hms.Web.Auth;
using Hms.Web.Models.ViewModels.Research;
using Hms.Web.Services.Research;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hms.Web.Controllers;

/// <summary>Browse all recall notices (paged) and open one notice's details. Employees only.</summary>
[Authorize(Policy = Policies.EmployeeOnly)]
public class NoticesController : Controller
{
    private readonly ISearchService _search;
    private readonly IReviewService _reviews;
    private readonly INoticeService _notices;
    private readonly ILogger<NoticesController> _logger;

    public NoticesController(ISearchService search, IReviewService reviews, INoticeService notices, ILogger<NoticesController> logger)
    {
        _search = search;
        _reviews = reviews;
        _notices = notices;
        _logger = logger;
    }

    public async Task<IActionResult> Index(int page = 1, CancellationToken cancellationToken = default)
    {
        var criteria = new SearchCriteria { Page = page };
        try
        {
            var result = await _search.SearchAsync(criteria, cancellationToken: cancellationToken);
            var myReviews = (await _reviews.ListAsync(User.RequireUserId(), cancellationToken))
                .Select(r => new ReviewOption(r.Id, r.Title, r.Status))
                .ToList();
            return View(new SearchPageViewModel { Criteria = criteria, Result = result, MyReviews = myReviews });
        }
        catch (Exception ex) when (ex is DbException or InvalidOperationException)
        {
            _logger.LogError(ex, "Listing notices failed.");
            ModelState.AddModelError(string.Empty, "The notices could not be loaded right now. Please try again.");
            return View(new SearchPageViewModel { Criteria = criteria });
        }
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var details = await _notices.GetDetailsAsync(id, User.RequireUserId(), cancellationToken);
        return details == null ? this.NotFoundPage("That notice does not exist.") : View(details);
    }
}
