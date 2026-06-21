namespace OnlineStore.ViewModels;

public class AdminProductListViewModel
{
    public IReadOnlyList<AdminProductRowViewModel> Products { get; init; } = [];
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
