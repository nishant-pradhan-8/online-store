namespace OnlineStore.ViewModels;

public class CartIndexViewModel
{
    public IReadOnlyList<CartItemViewModel> Items { get; init; } = [];
    public decimal Shipping { get; init; }
}
