using Microsoft.AspNetCore.Mvc;
using OnlineStore.Services;
using OnlineStore.ViewModels;

namespace OnlineStore.Controllers;

public class WishlistController(IProductService productService) : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        ViewData["Title"] = "Favourites";
        return View(new WishlistViewModel());
    }

    [HttpGet]
    public async Task<IActionResult> Items([FromQuery] string? ids)
    {
        var productIds = ParseIds(ids);
        var model = await productService.GetWishlistProductsAsync(productIds);
        return PartialView("_WishlistItems", model);
    }

    private static IReadOnlyList<int> ParseIds(string? ids)
    {
        if (string.IsNullOrWhiteSpace(ids))
            return [];

        return ids
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(value => int.TryParse(value, out var id) ? id : 0)
            .Where(id => id > 0)
            .Distinct()
            .Take(50)
            .ToList();
    }
}
