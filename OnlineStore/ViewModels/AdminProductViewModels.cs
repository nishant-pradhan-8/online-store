namespace OnlineStore.ViewModels;

public class AdminProductListViewModel
{
    public string Search { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public IReadOnlyList<AdminProductRowViewModel> Products { get; init; } = [];

    public bool HasFilters =>
        !string.IsNullOrWhiteSpace(Search) ||
        !string.IsNullOrWhiteSpace(Status);
}

public class AdminProductRowViewModel
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string PriceDisplay { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int VariantCount { get; set; }
}
