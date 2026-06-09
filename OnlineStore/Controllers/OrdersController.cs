using Microsoft.AspNetCore.Mvc;
using OnlineStore.Filters;
using OnlineStore.ViewModels;

namespace OnlineStore.Controllers;

public class OrdersController : Controller
{
    [HttpGet]
    [SessionAuthorize]
    public IActionResult History()
    {
        return View(new OrderHistoryViewModel { Orders = GetOrderHistory() });
    }

    private static IReadOnlyList<OrderHistoryItemViewModel> GetOrderHistory() =>
    [
        new()
        {
            OrderId = 1042,
            OrderNumber = "#1042",
            OrderDateDisplay = "March 15, 2024",
            Status = "Delivered",
            TotalDisplay = "$ 297",
            ItemCount = 3,
            PaymentMethod = "Credit Card",
            Items =
            [
                new()
                {
                    ProductName = "Full Sleeve Zipper",
                    Size = "L",
                    ColorName = "Black",
                    Quantity = 1,
                    UnitPriceDisplay = "$ 99",
                    ImageUrl = "https://images.unsplash.com/photo-1583743814966-8936f5b7be1a?w=200&h=260&fit=crop",
                    ImageAlt = "Full sleeve zipper t-shirt"
                },
                new()
                {
                    ProductName = "Basic Heavy Weight T-Shirt",
                    Size = "L",
                    ColorName = "Black",
                    Quantity = 1,
                    UnitPriceDisplay = "$ 99",
                    ImageUrl = "https://images.unsplash.com/photo-1618354691373-d851c5c3a990?w=200&h=260&fit=crop",
                    ImageAlt = "Basic heavy weight t-shirt"
                },
                new()
                {
                    ProductName = "Basic Slim Fit T-Shirt",
                    Size = "M",
                    ColorName = "White",
                    Quantity = 1,
                    UnitPriceDisplay = "$ 99",
                    ImageUrl = "https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?w=200&h=260&fit=crop",
                    ImageAlt = "Basic slim fit t-shirt"
                }
            ]
        },
        new()
        {
            OrderId = 1038,
            OrderNumber = "#1038",
            OrderDateDisplay = "February 28, 2024",
            Status = "Shipped",
            TotalDisplay = "$ 199",
            ItemCount = 1,
            PaymentMethod = "PayPal",
            Items =
            [
                new()
                {
                    ProductName = "Abstract Print Shirt",
                    Size = "L",
                    ColorName = "Black",
                    Quantity = 1,
                    UnitPriceDisplay = "$ 99",
                    ImageUrl = "https://images.unsplash.com/photo-1576566588028-4147f3842f27?w=200&h=260&fit=crop",
                    ImageAlt = "Abstract print shirt"
                }
            ]
        },
        new()
        {
            OrderId = 1021,
            OrderNumber = "#1021",
            OrderDateDisplay = "February 10, 2024",
            Status = "Processing",
            TotalDisplay = "$ 398",
            ItemCount = 2,
            PaymentMethod = "Credit Card",
            Items =
            [
                new()
                {
                    ProductName = "Full Sleeve Zipper",
                    Size = "XL",
                    ColorName = "Grey",
                    Quantity = 1,
                    UnitPriceDisplay = "$ 199",
                    ImageUrl = "https://images.unsplash.com/photo-1622445275463-afa2ab738c34?w=200&h=260&fit=crop",
                    ImageAlt = "Full sleeve zipper tee in black"
                },
                new()
                {
                    ProductName = "Basic Slim Fit T-Shirt",
                    Size = "S",
                    ColorName = "Grey",
                    Quantity = 1,
                    UnitPriceDisplay = "$ 199",
                    ImageUrl = "https://images.unsplash.com/photo-1596755094514-f87e34085b2c?w=200&h=260&fit=crop",
                    ImageAlt = "Basic slim fit tee in grey"
                }
            ]
        },
        new()
        {
            OrderId = 1005,
            OrderNumber = "#1005",
            OrderDateDisplay = "January 5, 2024",
            Status = "Cancelled",
            TotalDisplay = "$ 99",
            ItemCount = 1,
            PaymentMethod = "Credit Card",
            Items =
            [
                new()
                {
                    ProductName = "Abstract Print Shirt",
                    Size = "M",
                    ColorName = "Mint",
                    Quantity = 1,
                    UnitPriceDisplay = "$ 99",
                    ImageUrl = "https://images.unsplash.com/photo-1576566588028-4147f3842f27?w=200&h=260&fit=crop",
                    ImageAlt = "Abstract print shirt"
                }
            ]
        }
    ];
}
