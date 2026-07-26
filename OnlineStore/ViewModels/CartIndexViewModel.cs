namespace OnlineStore.ViewModels;

public class CartIndexViewModel
{
    public IReadOnlyList<CartItemViewModel> Items { get; init; } = [];
    public decimal Shipping { get; init; }
    public decimal Subtotal { get; init; }
    public decimal Total { get; init; }
    public string SubtotalDisplay { get; init; } = string.Empty;
    public string ShippingDisplay { get; init; } = string.Empty;
    public string TotalDisplay { get; init; } = string.Empty;
}
