namespace OnlineStore.ViewModels;

public class ProductFilterViewModel
{
    public string? Search { get; set; }

    public List<string> Size { get; set; } = [];

    public List<string> Availability { get; set; } = [];

    public List<int> Category { get; set; } = [];

    public List<string> Price { get; set; } = [];

    public List<string> Color { get; set; } = [];

    public int Page { get; set; } = 1;

    public bool IsSizeSelected(string size) =>
        Size.Contains(size, StringComparer.OrdinalIgnoreCase);

    public bool IsAvailabilitySelected(string value) =>
        Availability.Contains(value, StringComparer.OrdinalIgnoreCase);

    public bool IsCategorySelected(int categoryId) =>
        Category.Contains(categoryId);

    public bool IsPriceSelected(string value) =>
        Price.Contains(value, StringComparer.OrdinalIgnoreCase);

    public bool IsColorSelected(string color) =>
        Color.Contains(color, StringComparer.OrdinalIgnoreCase);
}
