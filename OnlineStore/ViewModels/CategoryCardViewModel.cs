namespace OnlineStore.ViewModels;

public class CategoryCardViewModel
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string ImageAlt { get; set; } = string.Empty;
    public int ProductCount { get; set; }

    /// <summary>Subcategories exist in the catalog but are not shown on the homepage.</summary>
    public IReadOnlyList<string> Subcategories { get; set; } = [];
}
