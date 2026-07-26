namespace OnlineStore.ViewModels;

public class ProductDetailViewModel
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Price { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public IReadOnlyList<ProductImageViewModel> Images { get; init; } = [];
    public IReadOnlyList<ProductColorOptionViewModel> Colors { get; init; } = [];
    public IReadOnlyList<string> Sizes { get; init; } = ["XS", "S", "M", "L", "XL", "2X"];
    public IReadOnlyList<ProductReviewViewModel> Reviews { get; init; } = [];
    public double AverageRating { get; set; }
    public int ReviewCount { get; set; }
}
