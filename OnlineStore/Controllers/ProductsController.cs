using Microsoft.AspNetCore.Mvc;
using OnlineStore.Helpers;
using OnlineStore.Services;
using OnlineStore.ViewModels;

namespace OnlineStore.Controllers;

public class ProductsController(IProductService productService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(ProductFilterViewModel filters)
    {
        return View(await productService.GetProductsIndexAsync(filters));
    }

    [HttpGet]
    public async Task<IActionResult> Detail(int id)
    {
        var product = await productService.GetProductDetailAsync(id, SessionHelper.GetUserId(HttpContext));
        if (product is null)
            return NotFound();

        return View(product);
    }

    [HttpGet]
    public async Task<IActionResult> RecentlyViewed([FromQuery] string? ids, [FromQuery] int? excludeId)
    {
        var productIds = ParseIds(ids)
            .Where(id => excludeId is null || id != excludeId.Value)
            .Take(8)
            .ToList();

        var products = await productService.GetProductCardsByIdsAsync(productIds);
        return PartialView("_ProductCardRow", products);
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
