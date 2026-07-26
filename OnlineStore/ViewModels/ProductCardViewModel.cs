namespace OnlineStore.ViewModels;

public class ProductCardViewModel
{
    public int ProductId { get; set; }
    public string Category { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string Price { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string ImageAlt { get; set; } = string.Empty;
    public string DefaultSize { get; set; } = string.Empty;
    public string DefaultColor { get; set; } = string.Empty;
    public bool CanAddToCart { get; set; }
}
