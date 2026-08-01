namespace OnlineStore.ViewModels;

public class ProductDetailViewModel
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Price { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public IReadOnlyList<ProductImageViewModel> Images { get; init; } = [];
    public IReadOnlyList<ProductColorOptionViewModel> Colors { get; init; } = [];
    public IReadOnlyList<string> Sizes { get; init; } = [];
    public IReadOnlyList<ProductVariantAvailabilityViewModel> Variants { get; init; } = [];
    public IReadOnlyList<ProductReviewViewModel> Reviews { get; init; } = [];
    public double AverageRating { get; set; }
    public int ReviewCount { get; set; }
    public bool IsLoggedIn { get; set; }
    public bool HasPurchased { get; set; }
    public bool CanWriteReview { get; set; }
    public bool CanEditReview { get; set; }
    public int? ReviewOrderId { get; set; }
    public ProductFeedbackSubmitViewModel? ReviewForm { get; set; }
    public IReadOnlyList<ProductCardViewModel> RelatedProducts { get; init; } = [];
}

public class ProductVariantAvailabilityViewModel
{
    public string Size { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public int StockQuantity { get; set; }
}
