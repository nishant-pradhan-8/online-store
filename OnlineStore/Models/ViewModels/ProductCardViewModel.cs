namespace OnlineStore.Models.ViewModels;

public class ProductCardViewModel
{
    public string Category { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string Price { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string ImageAlt { get; set; } = string.Empty;
    public bool ShowAddButton { get; set; }
    public bool TallImage { get; set; }
}
