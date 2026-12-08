using Hms.Web.Models;
using Hms.Web.Models.ViewModels.Collab;
using Hms.Web.Services.Collab;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Hms.Web.Controllers;

/// <summary>Login, logout, customer self-registration and the access denied page.</summary>
public class AccountController : Controller
{
    private readonly SignInManager<ApplicationUser> _signIn;
    private readonly IUserAdminService _userAdmin;
    private readonly ILogger<AccountController> _logger;
    private readonly bool _devAuth;

    public AccountController(SignInManager<ApplicationUser> signIn, IUserAdminService userAdmin, IConfiguration config, ILogger<AccountController> logger)
    {
        _signIn = signIn;
        _userAdmin = userAdmin;
        _logger = logger;
        _devAuth = config.GetValue<bool>("Auth:UseDevAuth");
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["DevAuth"] = _devAuth;
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        ViewData["DevAuth"] = _devAuth;
        if (_devAuth)
        {
            ModelState.AddModelError(string.Empty, "Real login is switched off while development authentication is on. Use the Dev user menu instead.");
            return View(model);
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _signIn.PasswordSignInAsync(model.Email.Trim(), model.Password, model.RememberMe, lockoutOnFailure: true);
        if (result.Succeeded)
        {
            return IsSafeReturnUrl(model.ReturnUrl) ? LocalRedirect(model.ReturnUrl!) : RedirectToAction("Index", "Home");
        }

        if (result.IsLockedOut)
        {
            _logger.LogWarning("Locked-out account attempted to sign in: {Email}", model.Email);
            ModelState.AddModelError(string.Empty, "This account is temporarily locked after too many failed attempts. Try again in a few minutes.");
        }
        else
        {
            ModelState.AddModelError(string.Empty, "The email address or password is not correct.");
        }

        model.Password = string.Empty;
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        if (!_devAuth)
        {
            await _signIn.SignOutAsync();
        }

        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var request = new NewCustomerRequest(model.DisplayName, model.Organisation, model.Email, model.Password);
        var result = await _userAdmin.CreateCustomerAsync(request, actorId: null);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            return View(model);
        }

        TempData["Success"] = "Your account has been created. You can now log in.";
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return View();
    }

    private bool IsSafeReturnUrl(string? returnUrl) => !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl);
}
