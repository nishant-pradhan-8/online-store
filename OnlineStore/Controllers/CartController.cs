using Microsoft.AspNetCore.Mvc;
using OnlineStore.ViewModels;

namespace OnlineStore.Controllers;

public class CartController : Controller
{
    public IActionResult Index()
    {
        return View(new CartIndexViewModel
        {
            Items = GetCartItems(),
            Shipping = 10m
        });
    }

    private static IReadOnlyList<CartItemViewModel> GetCartItems() =>
    [
        new()
        {
            CartItemId = 1,
            ProductId = 3,
            Category = "Cotton T Shirt",
            ProductName = "Full Sleeve Zipper",
            PriceDisplay = "$ 99",
            UnitPrice = 99m,
            ImageUrl = "https://images.unsplash.com/photo-1583743814966-8936f5b7be1a?w=600&h=800&fit=crop",
            ImageAlt = "Full sleeve zipper t-shirt",
            Size = "L",
            ColorHex = "#1a1a1a",
            ColorName = "Black",
            Quantity = 1
        },
        new()
        {
            CartItemId = 2,
            ProductId = 4,
            Category = "Cotton T Shirt",
            ProductName = "Basic Heavy Weight T-Shirt",
            PriceDisplay = "$ 99",
            UnitPrice = 99m,
            ImageUrl = "https://images.unsplash.com/photo-1618354691373-d851c5c3a990?w=600&h=800&fit=crop",
            ImageAlt = "Basic heavy weight t-shirt",
            Size = "L",
            ColorHex = "#1a1a1a",
            ColorName = "Black",
            Quantity = 1
        },
        new()
        {
            CartItemId = 3,
            ProductId = 2,
            Category = "Cotton T Shirt",
            ProductName = "Basic Slim Fit T-Shirt",
            PriceDisplay = "$ 99",
            UnitPrice = 99m,
            ImageUrl = "https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?w=600&h=800&fit=crop",
            ImageAlt = "Basic slim fit t-shirt in white",
            Size = "L",
            ColorHex = "#1a1a1a",
            ColorName = "Black",
            Quantity = 1
        }
    ];
}
