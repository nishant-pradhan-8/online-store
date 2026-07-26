using Microsoft.AspNetCore.Mvc;
using OnlineStore.Filters;
using OnlineStore.Helpers;
using OnlineStore.Services;
using OnlineStore.ViewModels;

namespace OnlineStore.Controllers;

public class FeedbackController(IFeedbackService feedbackService) : Controller
{
    [HttpGet]
    [SessionAuthorize]
    public async Task<IActionResult> Submit(int orderId, int productId, CancellationToken cancellationToken)
    {
        var userId = SessionHelper.GetUserId(HttpContext)!.Value;
        var result = await feedbackService.GetSubmitFormAsync(userId, orderId, productId, cancellationToken);

        if (!result.Success || result.Model is null)
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Unable to open feedback form.";
            return RedirectToAction("History", "Orders");
        }

        return View(result.Model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [SessionAuthorize]
    public async Task<IActionResult> Submit(ProductFeedbackSubmitViewModel model, CancellationToken cancellationToken)
    {
        var userId = SessionHelper.GetUserId(HttpContext)!.Value;

        if (!ModelState.IsValid)
        {
            var form = await feedbackService.GetSubmitFormAsync(userId, model.OrderId, model.ProductId, cancellationToken);
            if (!form.Success || form.Model is null)
            {
                TempData["ErrorMessage"] = form.ErrorMessage ?? "Unable to submit feedback.";
                return RedirectToAction("History", "Orders");
            }

            model.ProductName = form.Model.ProductName;
            model.OrderNumber = form.Model.OrderNumber;
            return View(model);
        }

        var result = await feedbackService.SubmitProductFeedbackAsync(userId, model, cancellationToken);
        if (!result.Success || result.ProductId is null)
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Unable to submit feedback.";
            return RedirectToAction("History", "Orders");
        }

        TempData["SuccessMessage"] = "Thank you for your review.";
        return RedirectToAction("Detail", "Products", new { id = result.ProductId });
    }

    [HttpGet]
    public IActionResult General()
    {
        return View(new GeneralFeedbackViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> General(GeneralFeedbackViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await feedbackService.SubmitGeneralFeedbackAsync(model, cancellationToken);
        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            return View(model);
        }

        TempData["SuccessMessage"] = "Thank you for your feedback. We appreciate you writing in.";
        return RedirectToAction(nameof(General));
    }
}
