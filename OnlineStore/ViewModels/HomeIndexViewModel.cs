namespace OnlineStore.ViewModels;

public class HomeIndexViewModel
{
    public IReadOnlyList<ProductCardViewModel> FeaturedProducts { get; init; } = [];
    public IReadOnlyList<ProductCardViewModel> PopularProducts { get; init; } = [];
    public IReadOnlyList<CategoryCardViewModel> PrimaryCategories { get; init; } = [];
}
