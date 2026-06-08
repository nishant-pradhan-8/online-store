using Microsoft.AspNetCore.Mvc;
using OnlineStore.ViewModels;

namespace OnlineStore.Controllers;

public class ProductsController : Controller
{
    public IActionResult Index()
    {
        return View(new ProductsIndexViewModel { Products = GetProductListItems() });
    }

    public IActionResult Detail(int id)
    {
        var product = GetProductDetail(id);
        if (product is null)
            return NotFound();

        return View(product);
    }

    private static IReadOnlyList<ProductListItemViewModel> GetProductListItems() =>
    [
        new() { ProductId = 1, Category = "Cotton T Shirt", ProductName = "Abstract Print Shirt", Price = "$ 99", ImageUrl = "https://images.unsplash.com/photo-1576566588028-4147f3842f27?w=600&h=800&fit=crop", ImageAlt = "Abstract print shirt front view", ColorHex = "#1a1a1a", AdditionalColors = 5 },
        new() { ProductId = 2, Category = "Cotton T Shirt", ProductName = "Basic Slim Fit T-Shirt", Price = "$ 199", ImageUrl = "https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?w=600&h=800&fit=crop", ImageAlt = "Basic slim fit t-shirt in white", ColorHex = "#f5f5f5", AdditionalColors = 5 },
        new() { ProductId = 3, Category = "Cotton T Shirt", ProductName = "Full Sleeve Zipper", Price = "$ 199", ImageUrl = "https://images.unsplash.com/photo-1583743814966-8936f5b7be1a?w=600&h=800&fit=crop", ImageAlt = "Full sleeve zipper t-shirt", ColorHex = "#1a1a1a", AdditionalColors = 3 },
        new() { ProductId = 4, Category = "Cotton T Shirt", ProductName = "Basic Heavy Weight T-Shirt", Price = "$ 199", ImageUrl = "https://images.unsplash.com/photo-1618354691373-d851c5c3a990?w=600&h=800&fit=crop", ImageAlt = "Basic heavy weight t-shirt", ColorHex = "#c4a882", AdditionalColors = 4 },
        new() { ProductId = 5, Category = "Cotton T Shirt", ProductName = "Full Sleeve Zipper", Price = "$ 199", ImageUrl = "https://images.unsplash.com/photo-1622445275463-afa2ab738c34?w=600&h=800&fit=crop", ImageAlt = "Full sleeve zipper tee in black", ColorHex = "#2d2d2d", AdditionalColors = 2 },
        new() { ProductId = 6, Category = "Cotton T Shirt", ProductName = "Basic Slim Fit T-Shirt", Price = "$ 199", ImageUrl = "https://images.unsplash.com/photo-1596755094514-f87e34085b2c?w=600&h=800&fit=crop", ImageAlt = "Basic slim fit tee in grey", ColorHex = "#9e9e9e", AdditionalColors = 6 }
    ];

    private static ProductDetailViewModel? GetProductDetail(int id)
    {
        var catalog = new Dictionary<int, ProductDetailViewModel>
        {
            [1] = new()
            {
                ProductId = 1,
                ProductName = "Abstract Print Shirt",
                Price = "$ 99",
                Description = "Relaxed-fit shirt. Camp collar and short sleeves. Button-up front.",
                Images =
                [
                    new() { ImageUrl = "https://images.unsplash.com/photo-1576566588028-4147f3842f27?w=900&h=1100&fit=crop", ImageAlt = "Abstract print shirt front view" },
                    new() { ImageUrl = "https://images.unsplash.com/photo-1583743814966-8936f5b7be1a?w=900&h=1100&fit=crop", ImageAlt = "Abstract print shirt back view" },
                    new() { ImageUrl = "https://images.unsplash.com/photo-1618354691373-d851c5c3a990?w=900&h=1100&fit=crop", ImageAlt = "Abstract print shirt side view" },
                    new() { ImageUrl = "https://images.unsplash.com/photo-1622445275463-afa2ab738c34?w=900&h=1100&fit=crop", ImageAlt = "Abstract print shirt detail view" },
                    new() { ImageUrl = "https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?w=900&h=1100&fit=crop", ImageAlt = "Abstract print shirt styled view" }
                ],
                Colors =
                [
                    new() { Name = "Light Grey", Hex = "#d9d9d9" },
                    new() { Name = "Grey", Hex = "#808080" },
                    new() { Name = "Black", Hex = "#1a1a1a" },
                    new() { Name = "Mint", Hex = "#98d8c8" },
                    new() { Name = "White", Hex = "#ffffff" },
                    new() { Name = "Lavender", Hex = "#c8b6d8" }
                ]
            },
            [2] = CreateDetailFromList(2, "Relaxed-fit tee. Crew neck and short sleeves. Soft cotton fabric."),
            [3] = CreateDetailFromList(3, "Full sleeve design with front zipper. Regular fit and breathable cotton."),
            [4] = CreateDetailFromList(4, "Heavy weight cotton tee. Dropped shoulders and relaxed silhouette."),
            [5] = CreateDetailFromList(5, "Full sleeve zipper tee with ribbed cuffs. Classic regular fit."),
            [6] = CreateDetailFromList(6, "Slim fit cotton tee with clean minimal finish. Everyday essential.")
        };

        return catalog.GetValueOrDefault(id);
    }

    private static ProductDetailViewModel CreateDetailFromList(int id, string description)
    {
        var item = GetProductListItems().First(p => p.ProductId == id);

        return new ProductDetailViewModel
        {
            ProductId = item.ProductId,
            ProductName = item.ProductName,
            Price = item.Price,
            Description = description,
            Images =
            [
                new() { ImageUrl = item.ImageUrl.Replace("w=600", "w=900").Replace("h=800", "h=1100"), ImageAlt = $"{item.ProductName} front view" },
                new() { ImageUrl = "https://images.unsplash.com/photo-1583743814966-8936f5b7be1a?w=900&h=1100&fit=crop", ImageAlt = $"{item.ProductName} alternate view" },
                new() { ImageUrl = "https://images.unsplash.com/photo-1618354691373-d851c5c3a990?w=900&h=1100&fit=crop", ImageAlt = $"{item.ProductName} side view" },
                new() { ImageUrl = "https://images.unsplash.com/photo-1622445275463-afa2ab738c34?w=900&h=1100&fit=crop", ImageAlt = $"{item.ProductName} detail view" },
                new() { ImageUrl = "https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?w=900&h=1100&fit=crop", ImageAlt = $"{item.ProductName} styled view" }
            ],
            Colors =
            [
                new() { Name = "Black", Hex = "#1a1a1a" },
                new() { Name = "White", Hex = "#ffffff" },
                new() { Name = "Grey", Hex = "#808080" },
                new() { Name = "Beige", Hex = item.ColorHex },
                new() { Name = "Navy", Hex = "#1e3a5f" },
                new() { Name = "Olive", Hex = "#6b7c4d" }
            ]
        };
    }
}
