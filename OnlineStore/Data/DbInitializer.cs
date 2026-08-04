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
        await SeedAdminUserAsync(context);
        await SeedMemberUserAsync(context);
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
                "/images/products/abstract-print-shirt.jpg",
                createdAt,
                [("Black", ["M", "L", "XL"]), ("White", ["M", "L"]), ("Mint", ["M", "L"])]),

            CreateProduct(
                menTShirts,
                "Basic Slim Fit T-Shirt",
                "Relaxed-fit tee. Crew neck and short sleeves. Soft cotton fabric.",
                199m,
                "/images/products/basic-slim-fit-tshirt.jpg",
                createdAt,
                [("White", ["S", "M", "L", "XL"]), ("Grey", ["M", "L"]), ("Black", ["M", "L", "XL"])]),

            CreateProduct(
                menShirts,
                "Full Sleeve Zipper",
                "Full sleeve design with front zipper. Regular fit and breathable cotton.",
                199m,
                "/images/products/full-sleeve-zipper.jpg",
                createdAt,
                [("Black", ["M", "L", "XL"]), ("Navy", ["M", "L"])]),

            CreateProduct(
                menTShirts,
                "Basic Heavy Weight T-Shirt",
                "Heavy weight cotton tee. Dropped shoulders and relaxed silhouette.",
                199m,
                "/images/products/basic-heavy-weight-tshirt.jpg",
                createdAt,
                [("Beige", ["M", "L", "XL"]), ("Black", ["M", "L"])]),

            CreateProduct(
                menTrousers,
                "Relaxed Fit Chinos",
                "Classic chino trousers with a relaxed fit and clean tapered leg.",
                149m,
                "/images/products/relaxed-fit-chinos.jpg",
                createdAt,
                [("Beige", ["30", "32", "34"]), ("Navy", ["30", "32", "34"])]),

            CreateProduct(
                womenDresses,
                "Linen Wrap Dress",
                "Lightweight linen wrap dress with adjustable waist tie.",
                179m,
                "/images/products/linen-wrap-dress.jpg",
                createdAt,
                [("White", ["S", "M", "L"]), ("Lavender", ["S", "M"])]),

            CreateProduct(
                womenTops,
                "Classic Cotton Top",
                "Soft cotton top with a relaxed silhouette for everyday wear.",
                89m,
                "/images/products/classic-cotton-top.jpg",
                createdAt,
                [("White", ["S", "M", "L"]), ("Pink", ["S", "M"])]),

            CreateProduct(
                kidsBoys,
                "Kids Graphic Tee",
                "Soft cotton tee with a playful graphic print for everyday comfort.",
                59m,
                "/images/products/kids-graphic-tee.jpg",
                createdAt,
                [("Blue", ["S", "M", "L"]), ("Red", ["S", "M"])]));

        await context.SaveChangesAsync();
    }


    private static async Task SeedAdminUserAsync(OnlineStoreDbContext context)
    {
        if (await context.Users.AnyAsync(u => u.Email == "admin@gmail.com"))
            return;

        context.Users.Add(new User
        {
            Email = "admin@gmail.com",
            PasswordHash = PasswordHelper.HashPassword("Admin@123"),
            FullName = "Store Admin",
            Role = UserRole.Admin,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        });

        await context.SaveChangesAsync();
    }

    private static async Task SeedMemberUserAsync(OnlineStoreDbContext context)
    {
        if (await context.Users.AnyAsync(u => u.Email == "customer@gmail.com"))
            return;

        context.Users.Add(new User
        {
            Email = "customer@gmail.com",
            PasswordHash = PasswordHelper.HashPassword("Customer@123"),
            FullName = "Test Member",
            Phone = "9800000000",
            Address = "Kathmandu, Nepal",
            Role = UserRole.Member,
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
