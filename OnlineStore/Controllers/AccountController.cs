using Microsoft.AspNetCore.Mvc;
using OnlineStore.Filters;
using OnlineStore.Helpers;
using OnlineStore.Models;
using OnlineStore.Services;
using OnlineStore.ViewModels;

namespace OnlineStore.Controllers;

public class AccountController(IAuthService authService) : Controller
{
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (SessionHelper.IsAuthenticated(HttpContext))
            return RedirectToLocal(returnUrl);

        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
            return View(model);

        var result = await authService.LoginAsync(model);

        if (!result.Success || result.User is null)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Invalid email or password.");
            return View(model);
        }

        SignInUser(result.User);
        return RedirectToLocal(returnUrl);
    }

    [HttpGet]
    public IActionResult Register()
    {
        if (SessionHelper.IsAuthenticated(HttpContext))
            return RedirectToAction(nameof(HomeController.Index), "Home");

        return View(new RegisterViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await authService.RegisterAsync(model);

        if (!result.Success || result.User is null)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Registration failed.");
            return View(model);
        }

        SignInUser(result.User);

        TempData["SuccessMessage"] = "Welcome to Urban Attire! Your account has been created.";
        return RedirectToAction(nameof(HomeController.Index), "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [SessionAuthorize]
    public IActionResult Logout()
    {
        SessionHelper.Clear(HttpContext);
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    [SessionAuthorize]
    public async Task<IActionResult> Profile(CancellationToken cancellationToken)
    {
        var userId = SessionHelper.GetUserId(HttpContext)!.Value;
        var profile = await authService.GetProfileAsync(userId, cancellationToken);
        if (profile is null)
        {
            SessionHelper.Clear(HttpContext);
            TempData["ErrorMessage"] = "Your account was not found. Please sign in again.";
            return RedirectToAction(nameof(Login));
        }

        return View(profile);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [SessionAuthorize]
    public async Task<IActionResult> Profile(ProfileViewModel model, CancellationToken cancellationToken)
    {
        var userId = SessionHelper.GetUserId(HttpContext)!.Value;

        if (!ModelState.IsValid)
        {
            var existing = await authService.GetProfileAsync(userId, cancellationToken);
            if (existing is not null)
                model.MemberSince = existing.MemberSince;
            return View(model);
        }

        var result = await authService.UpdateProfileAsync(userId, model, cancellationToken);
        if (!result.Success || result.User is null)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Unable to update profile.");
            var existing = await authService.GetProfileAsync(userId, cancellationToken);
            if (existing is not null)
                model.MemberSince = existing.MemberSince;
            return View(model);
        }

        SignInUser(result.User);
        TempData["SuccessMessage"] = "Your profile has been updated.";
        return RedirectToAction(nameof(Profile));
    }

    private void SignInUser(User user) =>
        SessionHelper.SetUser(HttpContext, user);

    private IActionResult RedirectToLocal(string? returnUrl)
    {
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction(nameof(HomeController.Index), "Home");
    }
}
