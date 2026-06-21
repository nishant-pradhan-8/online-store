namespace OnlineStore.ViewModels;

public class ProductCategoryFilterViewModel
{
    public int CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public IReadOnlyList<ProductSubcategoryFilterViewModel> Subcategories { get; init; } = [];
}
