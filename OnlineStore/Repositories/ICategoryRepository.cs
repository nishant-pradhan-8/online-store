using OnlineStore.ViewModels;

namespace OnlineStore.Repositories;

public interface ICategoryRepository
{
    Task<IReadOnlyList<ProductCategoryFilterViewModel>> GetCategoryFiltersAsync();
    Task<IReadOnlyList<CategoryCardViewModel>> GetTopLevelCategoryCardsAsync();
}
