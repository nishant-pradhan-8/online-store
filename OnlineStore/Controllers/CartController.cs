using Microsoft.AspNetCore.Mvc;
using OnlineStore.Filters;
using OnlineStore.Helpers;
using OnlineStore.Services;
using OnlineStore.ViewModels;

namespace OnlineStore.Controllers;

[SessionAuthorize]
public class CartController(ICartService cartService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var userId = SessionHelper.GetUserId(HttpContext)!.Value;
        return View(await cartService.GetCartAsync(userId, cancellationToken));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(CartAddViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Please select a size and color before adding to cart.";
            return RedirectBack(model.ProductId);
        }

        var userId = SessionHelper.GetUserId(HttpContext)!.Value;
        var result = await cartService.AddAsync(userId, model, cancellationToken);

        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] =
            result.Success ? "Item added to your bag." : result.ErrorMessage;

        return RedirectBack(model.ProductId);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(CartUpdateViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Invalid quantity.";
            return RedirectToAction(nameof(Index));
        }

        var userId = SessionHelper.GetUserId(HttpContext)!.Value;
        var result = await cartService.UpdateAsync(userId, model, cancellationToken);

        if (!result.Success)
            TempData["ErrorMessage"] = result.ErrorMessage;

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(CartRemoveViewModel model, CancellationToken cancellationToken)
    {
        var userId = SessionHelper.GetUserId(HttpContext)!.Value;
        var result = await cartService.RemoveAsync(userId, model.CartItemId, cancellationToken);

        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] =
            result.Success ? "Item removed from your bag." : result.ErrorMessage;

        return RedirectToAction(nameof(Index));
    }

    private IActionResult RedirectBack(int productId)
    {
        var referer = Request.Headers.Referer.ToString();
        if (!string.IsNullOrWhiteSpace(referer)
            && Uri.TryCreate(referer, UriKind.Absolute, out var uri)
            && string.Equals(uri.Host, Request.Host.Host, StringComparison.OrdinalIgnoreCase))
        {
            var localUrl = uri.PathAndQuery;
            if (Url.IsLocalUrl(localUrl))
                return LocalRedirect(localUrl);
        }

        return RedirectToAction("Detail", "Products", new { id = productId });
    }
}
