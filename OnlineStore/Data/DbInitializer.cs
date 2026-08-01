using Microsoft.EntityFrameworkCore;
using OnlineStore.Helpers;
using OnlineStore.Models;

namespace OnlineStore.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<OnlineStoreDbContext>();

        await context.Database.MigrateAsync();

        await SeedCategoriesAsync(context);
        await SeedProductsAsync(context);
        await SeedProductImagesAsync(context);
        await SeedAdminUserAsync(context);
        await SeedCouponsAsync(context);
    }

    private static async Task SeedCouponsAsync(OnlineStoreDbContext context)
    {
        if (await context.Coupons.AnyAsync())
            return;

        var now = DateTime.UtcNow;
        context.Coupons.AddRange(
            new Coupon
            {
                Code = "WELCOME10",
                Description = "10% off your first order subtotal",
                DiscountType = CouponDiscountType.Percentage,
                DiscountValue = 10m,
                MinOrderAmount = 50m,
                MaxUses = 100,
                UsedCount = 0,
                StartsAt = now.Date,
                EndsAt = now.Date.AddMonths(6),
                IsActive = true,
                CreatedAt = now
            },
            new Coupon
            {
                Code = "SAVE50",
                Description = "50 off orders over 200",
                DiscountType = CouponDiscountType.FixedAmount,
                DiscountValue = 50m,
                MinOrderAmount = 200m,
                MaxUses = null,
                UsedCount = 0,
                StartsAt = now.Date,
                EndsAt = now.Date.AddMonths(3),
                IsActive = true,
                CreatedAt = now
            });

        await context.SaveChangesAsync();
    }

    private static async Task SeedCategoriesAsync(OnlineStoreDbContext context)
    {
        if (await context.Categories.AnyAsync())
            return;

        context.Categories.AddRange(
            new Category
            {
                CategoryName = "Men",
                Description = "Men's clothing and accessories.",
                ImageURL = "/images/categories/men-category.jpg",
                IsActive = true,
                Subcategories =
                [
                    new() { CategoryName = "T-Shirts", IsActive = true },
                    new() { CategoryName = "Shirts", IsActive = true },
                    new() { CategoryName = "Trousers", IsActive = true },
                    new() { CategoryName = "Jackets", IsActive = true },
                    new() { CategoryName = "Accessories", IsActive = true }
                ]
            },
            new Category
            {
                CategoryName = "Women",
                Description = "Women's clothing and accessories.",
                ImageURL = "/images/categories/women-category.jpg",
                IsActive = true,
                Subcategories =
                [
                    new() { CategoryName = "Dresses", IsActive = true },
                    new() { CategoryName = "Tops", IsActive = true },
                    new() { CategoryName = "Skirts", IsActive = true },
                    new() { CategoryName = "Outerwear", IsActive = true },
                    new() { CategoryName = "Accessories", IsActive = true }
                ]
            },
            new Category
            {
                CategoryName = "Kids",
                Description = "Kids' clothing and accessories.",
                ImageURL = "/images/categories/kids-category.jpg",
                IsActive = true,
                Subcategories =
                [
                    new() { CategoryName = "Boys", IsActive = true },
                    new() { CategoryName = "Girls", IsActive = true },
                    new() { CategoryName = "Infants", IsActive = true },
                    new() { CategoryName = "Footwear", IsActive = true }
                ]
            });

        await context.SaveChangesAsync();
    }

    private static async Task SeedProductsAsync(OnlineStoreDbContext context)
    {
        if (await context.Products.AnyAsync())
            return;

        var menTShirts = await GetSubcategoryIdAsync(context, "Men", "T-Shirts");
        var menShirts = await GetSubcategoryIdAsync(context, "Men", "Shirts");
        var menTrousers = await GetSubcategoryIdAsync(context, "Men", "Trousers");
        var womenDresses = await GetSubcategoryIdAsync(context, "Women", "Dresses");
        var womenTops = await GetSubcategoryIdAsync(context, "Women", "Tops");
        var kidsBoys = await GetSubcategoryIdAsync(context, "Kids", "Boys");

        var createdAt = DateTime.UtcNow;

        context.Products.AddRange(
            CreateProduct(
                menTShirts,
                "Abstract Print Shirt",
                "Relaxed-fit shirt. Camp collar and short sleeves. Button-up front.",
                99m,
                "https://images.unsplash.com/photo-1576566588028-4147f3842f27?w=600&h=800&fit=crop",
                createdAt,
                [("Black", ["M", "L", "XL"]), ("White", ["M", "L"]), ("Mint", ["M", "L"])]),

            CreateProduct(
                menTShirts,
                "Basic Slim Fit T-Shirt",
                "Relaxed-fit tee. Crew neck and short sleeves. Soft cotton fabric.",
                199m,
                "https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?w=600&h=800&fit=crop",
                createdAt,
                [("White", ["S", "M", "L", "XL"]), ("Grey", ["M", "L"]), ("Black", ["M", "L", "XL"])]),

            CreateProduct(
                menShirts,
                "Full Sleeve Zipper",
                "Full sleeve design with front zipper. Regular fit and breathable cotton.",
                199m,
                "https://images.unsplash.com/photo-1583743814966-8936f5b7be1a?w=600&h=800&fit=crop",
                createdAt,
                [("Black", ["M", "L", "XL"]), ("Navy", ["M", "L"])]),

            CreateProduct(
                menTShirts,
                "Basic Heavy Weight T-Shirt",
                "Heavy weight cotton tee. Dropped shoulders and relaxed silhouette.",
                199m,
                "https://images.unsplash.com/photo-1618354691373-d851c5c3a990?w=600&h=800&fit=crop",
                createdAt,
                [("Beige", ["M", "L", "XL"]), ("Black", ["M", "L"])]),

            CreateProduct(
                menTrousers,
                "Relaxed Fit Chinos",
                "Classic chino trousers with a relaxed fit and clean tapered leg.",
                149m,
                "https://images.unsplash.com/photo-1473966968603-faa1b0284bfa?w=600&h=800&fit=crop",
                createdAt,
                [("Beige", ["30", "32", "34"]), ("Navy", ["30", "32", "34"])]),

            CreateProduct(
                womenDresses,
                "Linen Wrap Dress",
                "Lightweight linen wrap dress with adjustable waist tie.",
                179m,
                "https://images.unsplash.com/photo-1490481651871-ab68de25d43d?w=600&h=800&fit=crop",
                createdAt,
                [("White", ["S", "M", "L"]), ("Lavender", ["S", "M"])]),

            CreateProduct(
                womenTops,
                "Classic Cotton Top",
                "Soft cotton top with a relaxed silhouette for everyday wear.",
                89m,
                "https://images.unsplash.com/photo-1434389677669-e08b4cac3105?w=600&h=800&fit=crop",
                createdAt,
                [("White", ["S", "M", "L"]), ("Pink", ["S", "M"])]),

            CreateProduct(
                kidsBoys,
                "Kids Graphic Tee",
                "Soft cotton tee with a playful graphic print for everyday comfort.",
                59m,
                "https://images.unsplash.com/photo-1519457431-44ccd924c271?w=600&h=800&fit=crop",
                createdAt,
                [("Blue", ["S", "M", "L"]), ("Red", ["S", "M"])]));

        await context.SaveChangesAsync();
    }

    private static async Task SeedProductImagesAsync(OnlineStoreDbContext context)
    {
        var productsNeedingImages = await context.Products
            .Include(p => p.ProductImages)
            .Where(p => p.ProductImages.Count == 0 && p.ImageURL != null && p.ImageURL != "")
            .ToListAsync();

        if (productsNeedingImages.Count == 0)
            return;

        foreach (var product in productsNeedingImages)
        {
            product.ProductImages.Add(new ProductImage
            {
                ImageURL = product.ImageURL!,
                SortOrder = 0,
                IsPrimary = true
            });
        }

        await context.SaveChangesAsync();
    }

    private static async Task SeedAdminUserAsync(OnlineStoreDbContext context)
    {
        if (await context.Users.AnyAsync())
            return;

        context.Users.Add(new User
        {
            Email = "admin@xivqr.com",
            PasswordHash = PasswordHelper.HashPassword("Admin@123"),
            FullName = "Store Admin",
            Role = UserRole.Admin,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        });

        await context.SaveChangesAsync();
    }

    private static Task<int> GetSubcategoryIdAsync(OnlineStoreDbContext context, string parentName, string subcategoryName) =>
        context.Categories
            .Where(c => c.CategoryName == subcategoryName
                && c.ParentCategory != null
                && c.ParentCategory.CategoryName == parentName)
            .Select(c => c.CategoryID)
            .FirstAsync();

    private static Product CreateProduct(
        int categoryId,
        string name,
        string description,
        decimal price,
        string imageUrl,
        DateTime createdAt,
        IEnumerable<(string Color, string[] Sizes)> variantOptions)
    {
        var product = new Product
        {
            CategoryID = categoryId,
            ProductName = name,
            Description = description,
            Price = price,
            ImageURL = imageUrl,
            IsActive = true,
            CreatedAt = createdAt,
            ProductImages =
            [
                new ProductImage
                {
                    ImageURL = imageUrl,
                    SortOrder = 0,
                    IsPrimary = true
                }
            ]
        };

        var skuPrefix = string.Concat(name.Where(char.IsLetterOrDigit).Take(8)).ToUpperInvariant();
        var variantIndex = 1;

        foreach (var (color, sizes) in variantOptions)
        {
            foreach (var size in sizes)
            {
                product.ProductVariants.Add(new ProductVariant
                {
                    Size = size,
                    Color = color,
                    StockQuantity = 25,
                    SKU = $"{skuPrefix}-{color[..Math.Min(3, color.Length)].ToUpperInvariant()}-{size}-{variantIndex++}"
                });
            }
        }

        return product;
    }
}
