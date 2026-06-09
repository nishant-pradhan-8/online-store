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
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Invalid username or password.");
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

        TempData["SuccessMessage"] = "Welcome to XIV QR! Your account has been created.";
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
    public IActionResult Profile()
    {
        return View(GetProfileData());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [SessionAuthorize]
    public IActionResult Profile(ProfileViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var existing = GetProfileData();
            model.Username = existing.Username;
            model.MemberSince = existing.MemberSince;
            return View(model);
        }

        TempData["SuccessMessage"] = "Your profile has been updated.";
        return RedirectToAction(nameof(Profile));
    }

    private ProfileViewModel GetProfileData() =>
        new()
        {
            Username = SessionHelper.GetUsername(HttpContext) ?? string.Empty,
            FullName = SessionHelper.GetFullName(HttpContext) ?? string.Empty,
            Email = "jane.doe@example.com",
            Phone = "+1 555 010 0234",
            Address = "123 Fashion Avenue, New York, NY 10001",
            MemberSince = "March 2024"
        };

    private void SignInUser(User user) =>
        SessionHelper.SetUser(HttpContext, user);

    private IActionResult RedirectToLocal(string? returnUrl)
    {
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction(nameof(HomeController.Index), "Home");
    }
}
