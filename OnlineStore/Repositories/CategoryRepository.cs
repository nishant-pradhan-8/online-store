using Microsoft.EntityFrameworkCore;
using OnlineStore.Data;
using OnlineStore.ViewModels;

namespace OnlineStore.Repositories;

public class CategoryRepository(OnlineStoreDbContext context) : ICategoryRepository
{
    public async Task<IReadOnlyList<ProductCategoryFilterViewModel>> GetCategoryFiltersAsync() =>
        await context.Categories
            .AsNoTracking()
            .Where(c => c.IsActive && c.ParentCategoryID == null)
            .OrderBy(c => c.CategoryName)
            .Select(c => new ProductCategoryFilterViewModel
            {
                CategoryId = c.CategoryID,
                Name = c.CategoryName,
                Subcategories = c.Subcategories
                    .Where(s => s.IsActive)
                    .OrderBy(s => s.CategoryName)
                    .Select(s => new ProductSubcategoryFilterViewModel
                    {
                        CategoryId = s.CategoryID,
                        Name = s.CategoryName,
                        ProductCount = s.Products.Count(p => p.IsActive)
                    })
                    .ToList()
            })
            .ToListAsync();

    public async Task<IReadOnlyList<CategoryCardViewModel>> GetTopLevelCategoryCardsAsync() =>
        await context.Categories
            .AsNoTracking()
            .Where(c => c.IsActive && c.ParentCategoryID == null)
            .OrderBy(c => c.CategoryName)
            .Select(c => new CategoryCardViewModel
            {
                CategoryId = c.CategoryID,
                Name = c.CategoryName,
                Slug = c.CategoryName.ToLower(),
                ImageUrl = c.ImageURL ?? string.Empty,
                ImageAlt = $"{c.CategoryName} fashion collection",
                ProductCount = c.Subcategories
                    .Where(s => s.IsActive)
                    .SelectMany(s => s.Products)
                    .Count(p => p.IsActive)
            })
            .ToListAsync();
}
