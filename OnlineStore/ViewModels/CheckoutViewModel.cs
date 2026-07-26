using System.ComponentModel.DataAnnotations;

namespace OnlineStore.ViewModels;

public class CheckoutViewModel
{
    [Required(ErrorMessage = "Shipping address is required.")]
    [StringLength(500, MinimumLength = 10, ErrorMessage = "Please enter a complete shipping address.")]
    [Display(Name = "Shipping Address")]
    public string ShippingAddress { get; set; } = string.Empty;

    [Required(ErrorMessage = "Payment method is required.")]
    [Display(Name = "Payment Method")]
    public string PaymentMethod { get; set; } = "Credit Card";

    public IReadOnlyList<CartItemViewModel> Items { get; set; } = [];
    public decimal Subtotal { get; set; }
    public decimal Shipping { get; set; }
    public decimal Total { get; set; }
    public string SubtotalDisplay { get; set; } = string.Empty;
    public string ShippingDisplay { get; set; } = string.Empty;
    public string TotalDisplay { get; set; } = string.Empty;

    public IReadOnlyList<string> PaymentMethods { get; init; } =
    [
        "Credit Card",
        "Debit Card",
        "PayPal",
        "Cash on Delivery"
    ];
}
