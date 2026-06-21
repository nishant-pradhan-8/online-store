namespace OnlineStore.ViewModels;

public class AdminCategoryListViewModel
{
    public IReadOnlyList<AdminCategoryRowViewModel> Categories { get; init; } = [];
}

public class AdminCategoryRowViewModel
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string? ParentCategoryName { get; set; }
    public int ProductCount { get; set; }
    public int SubcategoryCount { get; set; }
    public bool IsActive { get; set; }
}
