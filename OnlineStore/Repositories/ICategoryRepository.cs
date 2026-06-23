using OnlineStore.Models;
using OnlineStore.ViewModels;

namespace OnlineStore.Repositories;

public interface ICategoryRepository
{
    Task<IReadOnlyList<ProductCategoryFilterViewModel>> GetCategoryFiltersAsync();
    Task<IReadOnlyList<CategoryCardViewModel>> GetTopLevelCategoryCardsAsync();
    Task<IReadOnlyList<Category>> GetAllForAdminAsync(CancellationToken cancellationToken = default);
    Task<Category?> GetByIdForAdminAsync(int categoryId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AdminSelectOptionViewModel>> GetSubcategoryOptionsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AdminSelectOptionViewModel>> GetParentCategoryOptionsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> GetTopLevelCategoryNamesAsync(CancellationToken cancellationToken = default);
    Task<Category> CreateAsync(Category category, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(Category category, CancellationToken cancellationToken = default);
    Task<(bool Success, string? ErrorMessage)> DeleteAsync(int categoryId, CancellationToken cancellationToken = default);
}
