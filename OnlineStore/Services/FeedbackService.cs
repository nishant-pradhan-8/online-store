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
            OrderNumber = $"#{orderId}",
            ReturnUrl = $"/Products/Detail/{productId}#reviews"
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

    public async Task<(bool Success, int? ProductId, string? ErrorMessage)> UpdateProductFeedbackAsync(
        int userId,
        ProductFeedbackSubmitViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (!model.FeedbackId.HasValue)
            return (false, null, "Review not found.");

        var feedback = await feedbackRepository.GetByIdForUserAsync(model.FeedbackId.Value, userId, cancellationToken);
        if (feedback is null)
            return (false, null, "You can only edit your own reviews.");

        if (model.Rating is < 1 or > 5)
            return (false, feedback.ProductID, "Please select a rating between 1 and 5.");

        feedback.Rating = model.Rating;
        feedback.Comment = string.IsNullOrWhiteSpace(model.Comment) ? null : model.Comment.Trim();
        await feedbackRepository.UpdateAsync(feedback, cancellationToken);

        return (true, feedback.ProductID, null);
    }

    public async Task<(bool Success, int? ProductId, string? ErrorMessage)> DeleteProductFeedbackAsync(
        int userId,
        int feedbackId,
        CancellationToken cancellationToken = default)
    {
        var feedback = await feedbackRepository.GetByIdForUserAsync(feedbackId, userId, cancellationToken);
        if (feedback is null)
            return (false, null, "You can only delete your own reviews.");

        var productId = feedback.ProductID;
        await feedbackRepository.DeleteAsync(feedback, cancellationToken);
        return (true, productId, null);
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
            $"Urban Attire Visitor Feedback from {model.Name.Trim()}",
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
        int? currentUserId = null,
        CancellationToken cancellationToken = default)
    {
        var reviews = await feedbackRepository.GetByProductIdAsync(productId, cancellationToken);
        return reviews.Select(f => new ProductReviewViewModel
        {
            FeedbackId = f.FeedbackID,
            UserId = f.UserID,
            IsOwnReview = currentUserId.HasValue && f.UserID == currentUserId.Value,
            ReviewerName = f.User.FullName,
            Rating = f.Rating,
            Comment = f.Comment,
            CreatedAtDisplay = f.CreatedAt.ToLocalTime().ToString("MMMM d, yyyy")
        }).ToList();
    }

    public Task<int?> GetReviewableOrderIdAsync(
        int userId,
        int productId,
        CancellationToken cancellationToken = default) =>
        feedbackRepository.GetLatestReviewableOrderIdAsync(userId, productId, cancellationToken);

    public Task<bool> HasPurchasedProductAsync(
        int userId,
        int productId,
        CancellationToken cancellationToken = default) =>
        feedbackRepository.UserPurchasedProductAsync(userId, productId, cancellationToken);

    public async Task<ProductFeedbackSubmitViewModel?> GetEditFormAsync(
        int userId,
        int productId,
        CancellationToken cancellationToken = default)
    {
        var feedback = await feedbackRepository.GetLatestByUserAndProductAsync(userId, productId, cancellationToken);
        if (feedback is null)
            return null;

        var product = await productRepository.GetActiveProductByIdAsync(productId)
            ?? await productRepository.GetByIdForAdminAsync(productId, cancellationToken);

        return new ProductFeedbackSubmitViewModel
        {
            FeedbackId = feedback.FeedbackID,
            OrderId = feedback.OrderID,
            ProductId = productId,
            ProductName = product?.ProductName ?? string.Empty,
            OrderNumber = $"#{feedback.OrderID}",
            Rating = feedback.Rating,
            Comment = feedback.Comment,
            ReturnUrl = $"/Products/Detail/{productId}#reviews"
        };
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
