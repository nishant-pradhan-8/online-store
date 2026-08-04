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
            return LocalRedirect($"/Products/Detail/{productId}#reviews");
        }

        return View(result.Model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [SessionAuthorize]
    public async Task<IActionResult> Submit(ProductFeedbackSubmitViewModel model, CancellationToken cancellationToken)
    {
        var userId = SessionHelper.GetUserId(HttpContext)!.Value;
        var detailUrl = ResolveProductDetailUrl(model);
        var returnToDetail = IsProductDetailReturnUrl(model.ReturnUrl);

        if (!ModelState.IsValid)
        {
            if (returnToDetail)
            {
                TempData["ErrorMessage"] = "Please select a rating and check your comment.";
                return LocalRedirect(detailUrl);
            }

            return View(model);
        }

        var result = await feedbackService.SubmitProductFeedbackAsync(userId, model, cancellationToken);
        if (!result.Success || result.ProductId is null)
        {
            if (returnToDetail)
            {
                TempData["ErrorMessage"] = result.ErrorMessage ?? "Unable to submit feedback.";
                return LocalRedirect(detailUrl);
            }

            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Unable to submit feedback.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Thank you for your review.";
        return LocalRedirect($"/Products/Detail/{result.ProductId}#reviews");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [SessionAuthorize]
    public async Task<IActionResult> Update(ProductFeedbackSubmitViewModel model, CancellationToken cancellationToken)
    {
        var userId = SessionHelper.GetUserId(HttpContext)!.Value;
        var detailUrl = ResolveProductDetailUrl(model);

        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Please select a rating and check your comment.";
            return LocalRedirect(detailUrl);
        }

        var result = await feedbackService.UpdateProductFeedbackAsync(userId, model, cancellationToken);
        if (!result.Success || result.ProductId is null)
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Unable to update your review.";
            return LocalRedirect(detailUrl);
        }

        TempData["SuccessMessage"] = "Your review has been updated.";
        return LocalRedirect($"/Products/Detail/{result.ProductId}#reviews");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [SessionAuthorize]
    public async Task<IActionResult> Delete(int feedbackId, int productId, CancellationToken cancellationToken)
    {
        var userId = SessionHelper.GetUserId(HttpContext)!.Value;
        var result = await feedbackService.DeleteProductFeedbackAsync(userId, feedbackId, cancellationToken);

        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Unable to delete your review.";
            return LocalRedirect($"/Products/Detail/{productId}#reviews");
        }

        TempData["SuccessMessage"] = "Your review has been deleted.";
        return LocalRedirect($"/Products/Detail/{result.ProductId ?? productId}#reviews");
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

    private static bool IsProductDetailReturnUrl(string? returnUrl) =>
        !string.IsNullOrWhiteSpace(returnUrl)
        && returnUrl.StartsWith("/Products/Detail/", StringComparison.OrdinalIgnoreCase);

    private static string ResolveProductDetailUrl(ProductFeedbackSubmitViewModel model)
    {
        if (IsProductDetailReturnUrl(model.ReturnUrl))
        {
            return model.ReturnUrl!.Contains('#', StringComparison.Ordinal)
                ? model.ReturnUrl
                : model.ReturnUrl + "#reviews";
        }

        return $"/Products/Detail/{model.ProductId}#reviews";
    }
}
