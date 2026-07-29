namespace OnlineStore.ViewModels;

public class ProductImageViewModel
{
    public string ImageUrl { get; set; } = string.Empty;
    public string ImageAlt { get; set; } = string.Empty;

    /// <summary>Null/empty = shared gallery; otherwise matches a variant color name.</summary>
    public string? Color { get; set; }
}
