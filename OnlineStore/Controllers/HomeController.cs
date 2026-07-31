using Microsoft.AspNetCore.Mvc;
using OnlineStore.Services;
using OnlineStore.ViewModels;
using System.Diagnostics;

namespace OnlineStore.Controllers;

public class HomeController(IHomeService homeService) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(await homeService.GetIndexViewModelAsync());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Newsletter(NewsletterSignupViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .FirstOrDefault() ?? "Please enter a valid email address.";
            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] = "Thanks for subscribing — welcome to the XIV QR list.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
