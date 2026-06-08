using Microsoft.AspNetCore.Mvc;
using OnlineStore.ViewModels;

namespace OnlineStore.Controllers;

public class ProductsController : Controller
{
    public IActionResult Index()
    {
        var model = new ProductsIndexViewModel
        {
            Products =
            [
                new ProductListItemViewModel
                {
                    Category = "Cotton T Shirt",
                    ProductName = "Basic Slim Fit T-Shirt",
                    Price = "$ 199",
                    ImageUrl = "https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?w=600&h=800&fit=crop",
                    ImageAlt = "Basic slim fit t-shirt in white",
                    ColorHex = "#f5f5f5",
                    AdditionalColors = 5
                },
                new ProductListItemViewModel
                {
                    Category = "Cotton T Shirt",
                    ProductName = "Full Sleeve Zipper",
                    Price = "$ 199",
                    ImageUrl = "https://images.unsplash.com/photo-1583743814966-8936f5b7be1a?w=600&h=800&fit=crop",
                    ImageAlt = "Full sleeve zipper t-shirt",
                    ColorHex = "#1a1a1a",
                    AdditionalColors = 3
                },
                new ProductListItemViewModel
                {
                    Category = "Cotton T Shirt",
                    ProductName = "Basic Heavy Weight T-Shirt",
                    Price = "$ 199",
                    ImageUrl = "https://images.unsplash.com/photo-1576566588028-4147f3842f27?w=600&h=800&fit=crop",
                    ImageAlt = "Basic heavy weight t-shirt",
                    ColorHex = "#c4a882",
                    AdditionalColors = 4
                },
                new ProductListItemViewModel
                {
                    Category = "Cotton T Shirt",
                    ProductName = "Full Sleeve Zipper",
                    Price = "$ 199",
                    ImageUrl = "https://images.unsplash.com/photo-1618354691373-d851c5c3a990?w=600&h=800&fit=crop",
                    ImageAlt = "Full sleeve zipper tee in black",
                    ColorHex = "#2d2d2d",
                    AdditionalColors = 2
                },
                new ProductListItemViewModel
                {
                    Category = "Cotton T Shirt",
                    ProductName = "Basic Slim Fit T-Shirt",
                    Price = "$ 199",
                    ImageUrl = "https://images.unsplash.com/photo-1622445275463-afa2ab738c34?w=600&h=800&fit=crop",
                    ImageAlt = "Basic slim fit tee in grey",
                    ColorHex = "#9e9e9e",
                    AdditionalColors = 6
                },
                new ProductListItemViewModel
                {
                    Category = "Cotton T Shirt",
                    ProductName = "Basic Heavy Weight T-Shirt",
                    Price = "$ 199",
                    ImageUrl = "https://images.unsplash.com/photo-1596755094514-f87e34085b2c?w=600&h=800&fit=crop",
                    ImageAlt = "Basic heavy weight tee in cream",
                    ColorHex = "#e8dcc8",
                    AdditionalColors = 3
                }
            ]
        };

        return View(model);
    }
}
