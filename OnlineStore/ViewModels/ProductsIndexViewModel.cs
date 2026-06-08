namespace OnlineStore.ViewModels;

public class ProductsIndexViewModel
{
    public IReadOnlyList<ProductListItemViewModel> Products { get; init; } = [];
}
