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
