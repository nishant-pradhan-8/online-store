using Microsoft.AspNetCore.Mvc;
using OnlineStore.Filters;
using OnlineStore.Helpers;
using OnlineStore.Services;
using OnlineStore.ViewModels;

namespace OnlineStore.Controllers;

[SessionAuthorize(Roles = "Admin")]
public class AdminController(IAdminService adminService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Dashboard(string period = "7", CancellationToken cancellationToken = default)
    {
        return View(await adminService.GetDashboardAsync(period, cancellationToken));
    }

    [HttpGet]
    public async Task<IActionResult> Users(string? q, string? role, string? status, CancellationToken cancellationToken)
    {
        return View(await adminService.GetUsersAsync(q, role, status, cancellationToken));
    }

    [HttpGet]
    public async Task<IActionResult> UserEdit(int id, CancellationToken cancellationToken)
    {
        var model = await adminService.GetUserEditAsync(id, cancellationToken);
        if (model is null)
        {
            TempData["ErrorMessage"] = "User not found.";
            return RedirectToAction(nameof(Users));
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UserEdit(AdminUserEditViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await adminService.UpdateUserAsync(model, cancellationToken);
        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            return View(model);
        }

        TempData["SuccessMessage"] = $"User \"{model.FullName}\" updated successfully.";
        return RedirectToAction(nameof(Users));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UserDelete(int id, CancellationToken cancellationToken)
    {
        var result = await adminService.DeleteUserAsync(id, SessionHelper.GetUserId(HttpContext), cancellationToken);
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] =
            result.Success ? "User deactivated successfully." : result.ErrorMessage;
        return RedirectToAction(nameof(Users));
    }

    [HttpGet]
    public async Task<IActionResult> Products(string? q, string? status, CancellationToken cancellationToken)
    {
        return View(await adminService.GetProductsAsync(q, status, cancellationToken));
    }

    [HttpGet]
    public async Task<IActionResult> ProductCreate(CancellationToken cancellationToken)
    {
        var model = await adminService.GetProductFormAsync(null, cancellationToken);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> ProductEdit(int id, CancellationToken cancellationToken)
    {
        var model = await adminService.GetProductFormAsync(id, cancellationToken);
        if (model is null)
        {
            TempData["ErrorMessage"] = "Product not found.";
            return RedirectToAction(nameof(Products));
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(20_000_000)]
    public async Task<IActionResult> ProductCreate(AdminProductFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await PopulateProductFormLookupsAsync(model, null, cancellationToken);
            return View(model);
        }

        var result = await adminService.CreateProductAsync(model, cancellationToken);
        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            await PopulateProductFormLookupsAsync(model, null, cancellationToken);
            return View(model);
        }

        TempData["SuccessMessage"] = $"Product \"{model.ProductName}\" created successfully.";
        return RedirectToAction(nameof(Products));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(20_000_000)]
    public async Task<IActionResult> ProductEdit(AdminProductFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await PopulateProductFormLookupsAsync(model, model.ProductId, cancellationToken);
            return View(model);
        }

        var result = await adminService.UpdateProductAsync(model, cancellationToken);
        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            await PopulateProductFormLookupsAsync(model, model.ProductId, cancellationToken);
            return View(model);
        }

        TempData["SuccessMessage"] = $"Product \"{model.ProductName}\" updated successfully.";
        return RedirectToAction(nameof(Products));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ProductDelete(int id, CancellationToken cancellationToken)
    {
        var result = await adminService.DeleteProductAsync(id, cancellationToken);
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] =
            result.Success ? "Product deleted successfully." : result.ErrorMessage;
        return RedirectToAction(nameof(Products));
    }

    [HttpGet]
    public async Task<IActionResult> Categories(CancellationToken cancellationToken)
    {
        return View(await adminService.GetCategoriesAsync(cancellationToken));
    }

    [HttpGet]
    public async Task<IActionResult> CategoryCreate(CancellationToken cancellationToken)
    {
        var model = await adminService.GetCategoryFormAsync(null, cancellationToken);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> CategoryEdit(int id, CancellationToken cancellationToken)
    {
        var model = await adminService.GetCategoryFormAsync(id, cancellationToken);
        if (model is null)
        {
            TempData["ErrorMessage"] = "Category not found.";
            return RedirectToAction(nameof(Categories));
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(10_000_000)]
    public async Task<IActionResult> CategoryCreate(AdminCategoryFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            model.ParentCategories = (await adminService.GetCategoryFormAsync(null, cancellationToken))!.ParentCategories;
            return View(model);
        }

        var result = await adminService.CreateCategoryAsync(model, cancellationToken);
        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            model.ParentCategories = (await adminService.GetCategoryFormAsync(null, cancellationToken))!.ParentCategories;
            return View(model);
        }

        TempData["SuccessMessage"] = $"Category \"{model.CategoryName}\" created successfully.";
        return RedirectToAction(nameof(Categories));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(10_000_000)]
    public async Task<IActionResult> CategoryEdit(AdminCategoryFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await PopulateCategoryFormLookupsAsync(model, cancellationToken);
            return View(model);
        }

        var result = await adminService.UpdateCategoryAsync(model, cancellationToken);
        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            await PopulateCategoryFormLookupsAsync(model, cancellationToken);
            return View(model);
        }

        TempData["SuccessMessage"] = $"Category \"{model.CategoryName}\" updated successfully.";
        return RedirectToAction(nameof(Categories));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CategoryDelete(int id, CancellationToken cancellationToken)
    {
        var result = await adminService.DeleteCategoryAsync(id, cancellationToken);
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] =
            result.Success ? "Category deleted successfully." : result.ErrorMessage;
        return RedirectToAction(nameof(Categories));
    }

    [HttpGet]
    public async Task<IActionResult> Coupons(CancellationToken cancellationToken)
    {
        return View(await adminService.GetCouponsAsync(cancellationToken));
    }

    [HttpGet]
    public async Task<IActionResult> CouponCreate()
    {
        return View(await adminService.GetCouponFormAsync(null));
    }

    [HttpGet]
    public async Task<IActionResult> CouponEdit(int id, CancellationToken cancellationToken)
    {
        var model = await adminService.GetCouponFormAsync(id, cancellationToken);
        if (model is null)
        {
            TempData["ErrorMessage"] = "Coupon not found.";
            return RedirectToAction(nameof(Coupons));
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CouponCreate(AdminCouponFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await adminService.CreateCouponAsync(model, cancellationToken);
        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            return View(model);
        }

        TempData["SuccessMessage"] = $"Coupon \"{CouponHelper.NormalizeCode(model.Code)}\" created successfully.";
        return RedirectToAction(nameof(Coupons));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CouponEdit(AdminCouponFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await adminService.UpdateCouponAsync(model, cancellationToken);
        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            return View(model);
        }

        TempData["SuccessMessage"] = $"Coupon \"{CouponHelper.NormalizeCode(model.Code)}\" updated successfully.";
        return RedirectToAction(nameof(Coupons));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CouponDelete(int id, CancellationToken cancellationToken)
    {
        var result = await adminService.DeleteCouponAsync(id, cancellationToken);
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] =
            result.Success ? "Coupon deleted successfully." : result.ErrorMessage;
        return RedirectToAction(nameof(Coupons));
    }

    [HttpGet]
    public async Task<IActionResult> Orders(string? status, string? q, CancellationToken cancellationToken)
    {
        return View(await adminService.GetOrdersAsync(status, q, cancellationToken));
    }

    [HttpGet]
    public async Task<IActionResult> Payments(string? q, string? status, string? method, CancellationToken cancellationToken)
    {
        return View(await adminService.GetPaymentsAsync(q, status, method, cancellationToken));
    }

    [HttpPost]
    [Route("Admin/Orders/UpdateStatus")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int orderId, string status, string? returnStatus, string? q, CancellationToken cancellationToken)
    {
        var result = await adminService.UpdateOrderStatusAsync(orderId, status, cancellationToken);
        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            return RedirectToAction(nameof(Orders), new { status = returnStatus, q });
        }

        TempData["SuccessMessage"] = $"Order #{orderId} status updated to {status}.";
        return RedirectToAction(nameof(Orders), new { status = returnStatus ?? status, q });
    }

    private async Task PopulateProductFormLookupsAsync(
        AdminProductFormViewModel model,
        int? productId,
        CancellationToken cancellationToken)
    {
        var form = await adminService.GetProductFormAsync(productId, cancellationToken);
        model.ParentCategories = form?.ParentCategories ?? [];
        model.Categories = form?.Categories ?? [];
        model.ExistingImages = form?.ExistingImages ?? [];
        model.AvailableColors = form?.AvailableColors ?? ColorHelper.KnownColorNames;
        model.AvailableSizes = form?.AvailableSizes ?? ["XS", "S", "M", "L", "XL", "2X"];
        if (model.ParentCategoryId == 0 && model.CategoryId != 0)
        {
            var match = model.Categories.FirstOrDefault(c => c.Value == model.CategoryId);
            if (match?.ParentId is int parentId)
                model.ParentCategoryId = parentId;
        }

        if (model.Variants.Count == 0 && form?.Variants is { Count: > 0 })
            model.Variants = form.Variants.ToList();
    }

    private async Task PopulateCategoryFormLookupsAsync(
        AdminCategoryFormViewModel model,
        CancellationToken cancellationToken)
    {
        var form = await adminService.GetCategoryFormAsync(model.CategoryId, cancellationToken);
        model.ParentCategories = form?.ParentCategories ?? [];
        if (string.IsNullOrWhiteSpace(model.ExistingImageUrl))
            model.ExistingImageUrl = form?.ExistingImageUrl;
    }
}
