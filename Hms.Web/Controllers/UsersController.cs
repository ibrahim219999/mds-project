using Hms.Web.Auth;
using Hms.Web.Models.ViewModels.Collab;
using Hms.Web.Services.Collab;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hms.Web.Controllers;

/// <summary>Employee-only customer account management and the audit log.</summary>
[Authorize(Policy = Policies.EmployeeOnly)]
public class UsersController : Controller
{
    private readonly IUserAdminService _userAdmin;
    private readonly IAuditService _audit;

    public UsersController(IUserAdminService userAdmin, IAuditService audit)
    {
        _userAdmin = userAdmin;
        _audit = audit;
    }

    [HttpGet]
    public async Task<IActionResult> Index() => View(await _userAdmin.ListCustomersAsync());

    [HttpGet]
    public IActionResult Create() => View(new RegisterViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var request = new NewCustomerRequest(model.DisplayName, model.Organisation, model.Email, model.Password);
        var result = await _userAdmin.CreateCustomerAsync(request, User.RequireUserId());
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            return View(model);
        }

        TempData["Success"] = $"Customer account for {model.Email.Trim()} created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Audit(int? reviewId, int page = 1) =>
        View(await _audit.GetPageAsync(User.RequireUserId(), reviewId, page));
}
