using System.Data.Common;
using Hms.Web.Auth;
using Hms.Web.Models.ViewModels.Research;
using Hms.Web.Services.Research;
using Hms.Web.Services.Research.Smart;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hms.Web.Controllers;

/// <summary>The search page: keyword or smart search with filters, sorting and paging. Employees only.</summary>
[Authorize(Policy = Policies.EmployeeOnly)]
public class SearchController : Controller
{
    private readonly ISearchService _search;
    private readonly ISmartSearchService _smartSearch;
    private readonly IReviewService _reviews;
    private readonly ILogger<SearchController> _logger;

    public SearchController(ISearchService search, ISmartSearchService smartSearch, IReviewService reviews, ILogger<SearchController> logger)
    {
        _search = search;
        _smartSearch = smartSearch;
        _reviews = reviews;
        _logger = logger;
    }

    /// <summary>Runs the search described by the query string. Invalid input shows the form with errors and no results.</summary>
    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] SearchCriteria criteria, CancellationToken cancellationToken)
    {
        SearchResult? result = null;
        IReadOnlyList<ProductCodeOption> productCodes = Array.Empty<ProductCodeOption>();
        IReadOnlyList<ReviewOption> myReviews = Array.Empty<ReviewOption>();

        try
        {
            productCodes = await _search.GetProductCodesAsync(cancellationToken);
            myReviews = (await _reviews.ListAsync(User.RequireUserId(), cancellationToken))
                .Select(r => new ReviewOption(r.Id, r.Title, r.Status))
                .ToList();

            if (ModelState.IsValid)
            {
                result = criteria.Smart
                    ? await _smartSearch.SearchAsync(criteria, cancellationToken: cancellationToken)
                    : await _search.SearchAsync(criteria, cancellationToken: cancellationToken);
            }
        }
        catch (Exception ex) when (ex is DbException or InvalidOperationException)
        {
            _logger.LogError(ex, "Search failed.");
            ModelState.AddModelError(string.Empty, "The search could not be completed right now. Please try again.");
        }

        return View(new SearchPageViewModel
        {
            Criteria = criteria,
            Result = result,
            ProductCodes = productCodes,
            MyReviews = myReviews
        });
    }
}
