using OnlineStore.Repositories;
using OnlineStore.ViewModels;

namespace OnlineStore.Services;

public class HomeService(
    IProductRepository productRepository,
    ICategoryRepository categoryRepository) : IHomeService
{
    private const int FeaturedProductCount = 8;

    public async Task<HomeIndexViewModel> GetIndexViewModelAsync()
    {
        var products = await productRepository.GetFeaturedProductsAsync(FeaturedProductCount);

        return new HomeIndexViewModel
        {
            FeaturedProducts = products.Select(ProductMapper.ToCard).ToList(),
            PrimaryCategories = await categoryRepository.GetTopLevelCategoryCardsAsync()
        };
    }
}
