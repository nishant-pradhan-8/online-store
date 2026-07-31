namespace OnlineStore.ViewModels;

public class ProductsIndexViewModel
{
    public IReadOnlyList<ProductListItemViewModel> Products { get; init; } = [];
    public IReadOnlyList<ProductCategoryFilterViewModel> CategoryFilters { get; init; } = [];
    public IReadOnlyList<string> AvailableSizes { get; init; } = [];
    public ProductFilterViewModel Filters { get; init; } = new();
    public ProductFilterCountsViewModel FilterCounts { get; init; } = new();
    public PaginationViewModel Pagination { get; init; } = new();
}
