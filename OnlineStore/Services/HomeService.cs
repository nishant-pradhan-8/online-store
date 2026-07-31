using OnlineStore.Repositories;
using OnlineStore.ViewModels;

namespace OnlineStore.Services;

public class HomeService(
    IProductRepository productRepository,
    ICategoryRepository categoryRepository) : IHomeService
{
    private const int FeaturedProductCount = 8;
    private const int PopularProductCount = 8;

    public async Task<HomeIndexViewModel> GetIndexViewModelAsync()
    {
        var featured = await productRepository.GetFeaturedProductsAsync(FeaturedProductCount);
        var popular = await productRepository.GetPopularProductsAsync(PopularProductCount);

        return new HomeIndexViewModel
        {
            FeaturedProducts = featured.Select(ProductMapper.ToCard).ToList(),
            PopularProducts = popular.Select(ProductMapper.ToCard).ToList(),
            PrimaryCategories = await categoryRepository.GetTopLevelCategoryCardsAsync()
        };
    }
}
