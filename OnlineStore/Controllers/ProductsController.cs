using Microsoft.AspNetCore.Mvc;
using OnlineStore.Services;
using OnlineStore.ViewModels;

namespace OnlineStore.Controllers;

public class ProductsController(IProductService productService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(ProductFilterViewModel filters)
    {
        if (!Request.QueryString.HasValue)
            filters.Availability = ["in-stock"];

        return View(await productService.GetProductsIndexAsync(filters));
    }

    public async Task<IActionResult> Detail(int id)
    {
        var product = await productService.GetProductDetailAsync(id);
        if (product is null)
            return NotFound();

        return View(product);
    }
}
