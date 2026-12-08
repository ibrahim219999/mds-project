using Hms.Web.Auth;
using Hms.Web.Models.ViewModels.Research;
using Hms.Web.Services.Research;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hms.Web.Controllers;

/// <summary>List, save, re-run and delete the signed-in employee's saved searches.</summary>
[Authorize(Policy = Policies.EmployeeOnly)]
public class SavedSearchController : Controller
{
    private readonly ISavedSearchService _savedSearches;

    public SavedSearchController(ISavedSearchService savedSearches)
    {
        _savedSearches = savedSearches;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await _savedSearches.ListAsync(User.RequireUserId(), cancellationToken));

    /// <summary>Stores the criteria posted from the Search page under the given name.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(SaveSearchRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault(m => m.Length > 0)
                ?? "The search could not be saved.";
            return RedirectToSearch(request.Criteria);
        }

        var result = await _savedSearches.SaveAsync(User.RequireUserId(), request.Name, request.Criteria, cancellationToken);
        if (!result.Succeeded)
        {
            TempData["Error"] = result.Message;
            return RedirectToSearch(request.Criteria);
        }

        TempData["Success"] = $"Search \"{request.Name.Trim()}\" saved.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Re-runs a saved search by redirecting to the Search page with its criteria.</summary>
    [HttpGet]
    public async Task<IActionResult> Run(int id, CancellationToken cancellationToken)
    {
        var saved = await _savedSearches.GetAsync(id, User.RequireUserId(), cancellationToken);
        if (saved == null)
        {
            return NotFound();
        }

        if (saved.Criteria == null)
        {
            TempData["Error"] = "That saved search is damaged and cannot be run. Please delete it.";
            return RedirectToAction(nameof(Index));
        }

        return RedirectToSearch(saved.Criteria);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _savedSearches.DeleteAsync(id, User.RequireUserId(), cancellationToken);
        if (result.Status == OperationStatus.NotFound)
        {
            return NotFound();
        }

        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    private RedirectToActionResult RedirectToSearch(SearchCriteria criteria) =>
        RedirectToAction("Index", "Search", new RouteValueDictionary(criteria.ToRouteValues().ToDictionary(p => p.Key, p => (object?)p.Value)));
}
