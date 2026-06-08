namespace OnlineStore.ViewModels;

public class CartItemViewModel
{
    public int CartItemId { get; set; }
    public int ProductId { get; set; }
    public string Category { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string PriceDisplay { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string ImageAlt { get; set; } = string.Empty;
    public string Size { get; set; } = string.Empty;
    public string ColorHex { get; set; } = "#1a1a1a";
    public string ColorName { get; set; } = string.Empty;
    public int Quantity { get; set; } = 1;
}
