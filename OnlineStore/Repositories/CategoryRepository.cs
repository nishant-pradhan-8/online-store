using Microsoft.EntityFrameworkCore;
using OnlineStore.Data;
using OnlineStore.Models;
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

    public async Task<IReadOnlyList<Category>> GetAllForAdminAsync(CancellationToken cancellationToken = default) =>
        await context.Categories
            .AsNoTracking()
            .Include(c => c.ParentCategory)
            .Include(c => c.Subcategories)
            .Include(c => c.Products)
            .OrderBy(c => c.ParentCategoryID ?? c.CategoryID)
            .ThenBy(c => c.ParentCategoryID.HasValue ? 1 : 0)
            .ThenBy(c => c.CategoryName)
            .ToListAsync(cancellationToken);

    public Task<Category?> GetByIdForAdminAsync(int categoryId, CancellationToken cancellationToken = default) =>
        context.Categories
            .FirstOrDefaultAsync(c => c.CategoryID == categoryId, cancellationToken);

    public async Task<IReadOnlyList<AdminSelectOptionViewModel>> GetSubcategoryOptionsAsync(CancellationToken cancellationToken = default) =>
        await context.Categories
            .AsNoTracking()
            .Where(c => c.IsActive && c.ParentCategoryID != null)
            .OrderBy(c => c.ParentCategory!.CategoryName)
            .ThenBy(c => c.CategoryName)
            .Select(c => new AdminSelectOptionViewModel
            {
                Value = c.CategoryID,
                Label = c.CategoryName,
                ParentId = c.ParentCategoryID
            })
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<AdminSelectOptionViewModel>> GetParentCategoryOptionsAsync(CancellationToken cancellationToken = default) =>
        await context.Categories
            .AsNoTracking()
            .Where(c => c.IsActive && c.ParentCategoryID == null)
            .OrderBy(c => c.CategoryName)
            .Select(c => new AdminSelectOptionViewModel
            {
                Value = c.CategoryID,
                Label = c.CategoryName
            })
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<string>> GetTopLevelCategoryNamesAsync(CancellationToken cancellationToken = default) =>
        await context.Categories
            .AsNoTracking()
            .Where(c => c.IsActive && c.ParentCategoryID == null)
            .OrderBy(c => c.CategoryName)
            .Select(c => c.CategoryName)
            .ToListAsync(cancellationToken);

    public async Task<Category> CreateAsync(Category category, CancellationToken cancellationToken = default)
    {
        context.Categories.Add(category);
        await context.SaveChangesAsync(cancellationToken);
        return category;
    }

    public async Task<bool> UpdateAsync(Category category, CancellationToken cancellationToken = default)
    {
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<(bool Success, string? ErrorMessage)> DeleteAsync(int categoryId, CancellationToken cancellationToken = default)
    {
        var category = await context.Categories
            .Include(c => c.Subcategories)
            .Include(c => c.Products)
            .FirstOrDefaultAsync(c => c.CategoryID == categoryId, cancellationToken);

        if (category is null)
            return (false, "Category not found.");

        if (category.Subcategories.Count > 0)
            return (false, "Cannot delete a category that has subcategories.");

        if (category.Products.Count > 0)
            return (false, "Cannot delete a category that has products.");

        context.Categories.Remove(category);
        await context.SaveChangesAsync(cancellationToken);
        return (true, null);
    }
}
