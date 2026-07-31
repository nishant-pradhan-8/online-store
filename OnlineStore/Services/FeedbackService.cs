using OnlineStore.Helpers;
using OnlineStore.Models;
using OnlineStore.Repositories;
using OnlineStore.ViewModels;

namespace OnlineStore.Services;

public class FeedbackService(
    IFeedbackRepository feedbackRepository,
    IProductRepository productRepository,
    IConfiguration configuration,
    ILogger<FeedbackService> logger) : IFeedbackService
{
    public async Task<(bool Success, ProductFeedbackSubmitViewModel? Model, string? ErrorMessage)> GetSubmitFormAsync(
        int userId,
        int orderId,
        int productId,
        CancellationToken cancellationToken = default)
    {
        var validation = await ValidateEligibilityAsync(userId, orderId, productId, cancellationToken);
        if (!validation.Success)
            return (false, null, validation.ErrorMessage);

        var product = await productRepository.GetActiveProductByIdAsync(productId)
            ?? await productRepository.GetByIdForAdminAsync(productId, cancellationToken);

        if (product is null)
            return (false, null, "Product not found.");

        return (true, new ProductFeedbackSubmitViewModel
        {
            OrderId = orderId,
            ProductId = productId,
            ProductName = product.ProductName,
            OrderNumber = $"#{orderId}"
        }, null);
    }

    public async Task<(bool Success, int? ProductId, string? ErrorMessage)> SubmitProductFeedbackAsync(
        int userId,
        ProductFeedbackSubmitViewModel model,
        CancellationToken cancellationToken = default)
    {
        var validation = await ValidateEligibilityAsync(userId, model.OrderId, model.ProductId, cancellationToken);
        if (!validation.Success)
            return (false, null, validation.ErrorMessage);

        await feedbackRepository.CreateAsync(new Feedback
        {
            UserID = userId,
            OrderID = model.OrderId,
            ProductID = model.ProductId,
            Rating = model.Rating,
            Comment = string.IsNullOrWhiteSpace(model.Comment) ? null : model.Comment.Trim(),
            CreatedAt = DateTime.UtcNow
        }, cancellationToken);

        return (true, model.ProductId, null);
    }

    public async Task<(bool Success, string? ErrorMessage)> SubmitGeneralFeedbackAsync(
        GeneralFeedbackViewModel model,
        CancellationToken cancellationToken = default)
    {
        await feedbackRepository.CreateGeneralAsync(new GeneralFeedback
        {
            Name = model.Name.Trim(),
            Email = model.Email.Trim(),
            Message = model.Message.Trim(),
            CreatedAt = DateTime.UtcNow
        }, cancellationToken);

        var adminEmail = configuration["Smtp:AdminEmail"]
            ?? configuration["Smtp:From"]
            ?? "admin@xivqr.com";

        var sent = await SmtpMailHelper.SendAsync(
            configuration,
            logger,
            adminEmail,
            $"XIV QR Visitor Feedback from {model.Name.Trim()}",
            $"""
            New visitor feedback received.

            Name: {model.Name.Trim()}
            Email: {model.Email.Trim()}

            Message:
            {model.Message.Trim()}
            """,
            cancellationToken);

        if (!sent)
        {
            logger.LogWarning(
                "General feedback from {Email} was saved but email notification was not sent.",
                model.Email);
        }

        return (true, null);
    }

    public async Task<IReadOnlyList<ProductReviewViewModel>> GetProductReviewsAsync(
        int productId,
        CancellationToken cancellationToken = default)
    {
        var reviews = await feedbackRepository.GetByProductIdAsync(productId, cancellationToken);
        return reviews.Select(f => new ProductReviewViewModel
        {
            ReviewerName = f.User.FullName,
            Rating = f.Rating,
            Comment = f.Comment,
            CreatedAtDisplay = f.CreatedAt.ToLocalTime().ToString("MMMM d, yyyy")
        }).ToList();
    }

    private async Task<(bool Success, string? ErrorMessage)> ValidateEligibilityAsync(
        int userId,
        int orderId,
        int productId,
        CancellationToken cancellationToken)
    {
        var purchased = await feedbackRepository.UserPurchasedProductInOrderAsync(
            userId, orderId, productId, cancellationToken);

        if (!purchased)
            return (false, "You can only review products from your own orders.");

        var exists = await feedbackRepository.ExistsAsync(userId, orderId, productId, cancellationToken);
        if (exists)
            return (false, "You have already submitted feedback for this product on this order.");

        return (true, null);
    }
}
