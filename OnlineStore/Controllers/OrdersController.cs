using Microsoft.AspNetCore.Mvc;
using OnlineStore.Filters;
using OnlineStore.Helpers;
using OnlineStore.Services;
using OnlineStore.ViewModels;

namespace OnlineStore.Controllers;

[SessionAuthorize]
public class OrdersController(IOrderService orderService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Checkout(CancellationToken cancellationToken)
    {
        var userId = SessionHelper.GetUserId(HttpContext)!.Value;
        var model = await orderService.GetCheckoutAsync(userId, cancellationToken: cancellationToken);

        if (model is null)
        {
            TempData["ErrorMessage"] = "Your cart is empty.";
            return RedirectToAction("Index", "Cart");
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApplyCoupon(CheckoutViewModel model, CancellationToken cancellationToken)
    {
        var userId = SessionHelper.GetUserId(HttpContext)!.Value;
        return await RedisplayCheckoutAsync(userId, model, cancellationToken, showCouponFeedback: true);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(CheckoutViewModel model, CancellationToken cancellationToken)
    {
        var userId = SessionHelper.GetUserId(HttpContext)!.Value;

        if (!ModelState.IsValid)
            return await RedisplayCheckoutAsync(userId, model, cancellationToken);

        var result = await orderService.PlaceOrderAsync(userId, model, cancellationToken);
        if (!result.Success || result.OrderId is null)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Unable to place order.");
            return await RedisplayCheckoutAsync(userId, model, cancellationToken);
        }

        if (result.RequiresStripePayment)
            return RedirectToAction(nameof(Pay), new { id = result.OrderId });

        TempData["SuccessMessage"] = "Your order has been placed successfully.";
        return RedirectToAction(nameof(Confirmation), new { id = result.OrderId });
    }

    [HttpGet]
    public async Task<IActionResult> Pay(int id, CancellationToken cancellationToken)
    {
        var userId = SessionHelper.GetUserId(HttpContext)!.Value;
        var model = await orderService.GetStripePayAsync(userId, id, cancellationToken);

        if (model is null)
        {
            var confirmation = await orderService.GetConfirmationAsync(userId, id, cancellationToken);
            if (confirmation is not null)
                return RedirectToAction(nameof(Confirmation), new { id });

            TempData["ErrorMessage"] = "Order not found.";
            return RedirectToAction(nameof(History));
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmStripePayment(
        ConfirmStripePaymentViewModel model,
        CancellationToken cancellationToken)
    {
        var userId = SessionHelper.GetUserId(HttpContext)!.Value;

        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Unable to confirm payment.";
            return RedirectToAction(nameof(Pay), new { id = model.OrderId });
        }

        var result = await orderService.ConfirmStripePaymentAsync(userId, model, cancellationToken);
        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Unable to confirm payment.";
            return RedirectToAction(nameof(Pay), new { id = model.OrderId });
        }

        TempData["SuccessMessage"] = "Your order has been placed successfully.";
        return RedirectToAction(nameof(Confirmation), new { id = model.OrderId });
    }

    private async Task<IActionResult> RedisplayCheckoutAsync(
        int userId,
        CheckoutViewModel model,
        CancellationToken cancellationToken,
        bool showCouponFeedback = false)
    {
        var checkout = await orderService.GetCheckoutAsync(userId, model.CouponCode, cancellationToken);
        if (checkout is null)
        {
            TempData["ErrorMessage"] = "Your cart is empty.";
            return RedirectToAction("Index", "Cart");
        }

        model.Items = checkout.Items;
        model.Subtotal = checkout.Subtotal;
        model.Shipping = checkout.Shipping;
        model.DiscountAmount = checkout.DiscountAmount;
        model.Total = checkout.Total;
        model.SubtotalDisplay = checkout.SubtotalDisplay;
        model.ShippingDisplay = checkout.ShippingDisplay;
        model.DiscountDisplay = checkout.DiscountDisplay;
        model.TotalDisplay = checkout.TotalDisplay;
        model.CouponCode = checkout.CouponCode;
        model.CouponMessage = checkout.CouponMessage;

        if (showCouponFeedback)
        {
            if (model.HasCouponApplied)
                TempData["SuccessMessage"] = model.CouponMessage;
            else if (!string.IsNullOrWhiteSpace(model.CouponCode))
                TempData["ErrorMessage"] = model.CouponMessage ?? "Invalid coupon code.";
            else
                TempData["ErrorMessage"] = "Enter a coupon code to apply.";
        }

        return View(nameof(Checkout), model);
    }

    [HttpGet]
    public async Task<IActionResult> Confirmation(int id, CancellationToken cancellationToken)
    {
        var userId = SessionHelper.GetUserId(HttpContext)!.Value;
        var model = await orderService.GetConfirmationAsync(userId, id, cancellationToken);

        if (model is null)
        {
            TempData["ErrorMessage"] = "Order not found.";
            return RedirectToAction(nameof(History));
        }

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> History(CancellationToken cancellationToken)
    {
        var userId = SessionHelper.GetUserId(HttpContext)!.Value;
        return View(await orderService.GetHistoryAsync(userId, cancellationToken));
    }

    [HttpGet]
    public async Task<IActionResult> Status(int id, CancellationToken cancellationToken)
    {
        var userId = SessionHelper.GetUserId(HttpContext)!.Value;
        var model = await orderService.GetStatusAsync(userId, id, cancellationToken);

        if (model is null)
        {
            TempData["ErrorMessage"] = "Order not found.";
            return RedirectToAction(nameof(History));
        }

        return View(model);
    }
}
