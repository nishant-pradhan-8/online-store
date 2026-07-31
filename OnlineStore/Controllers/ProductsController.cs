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

    public async Task<IActionResult> Detail(int id)
    {
        var product = await productService.GetProductDetailAsync(id, SessionHelper.GetUserId(HttpContext));
        if (product is null)
            return NotFound();

        return View(product);
    }
}
