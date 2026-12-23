using System.ComponentModel.DataAnnotations;
using OnlineStore.Helpers;
using OnlineStore.Models;

namespace OnlineStore.ViewModels;

public class CheckoutViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Address is required.")]
    [StringLength(200, MinimumLength = 3)]
    [Display(Name = "Address Line 1")]
    public string AddressLine1 { get; set; } = string.Empty;

    [StringLength(200)]
    [Display(Name = "Address Line 2")]
    public string? AddressLine2 { get; set; }

    [Required(ErrorMessage = "City is required.")]
    [StringLength(100, MinimumLength = 2)]
    [Display(Name = "City")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "State / province is required.")]
    [StringLength(100, MinimumLength = 2)]
    [Display(Name = "State / Province")]
    public string StateProvince { get; set; } = string.Empty;

    [Required(ErrorMessage = "Postal code is required.")]
    [StringLength(20, MinimumLength = 3)]
    [Display(Name = "Postal Code")]
    public string PostalCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Country is required.")]
    [StringLength(100, MinimumLength = 2)]
    [Display(Name = "Country")]
    public string Country { get; set; } = string.Empty;

    [Required(ErrorMessage = "Payment method is required.")]
    [Display(Name = "Payment Method")]
    public string PaymentMethod { get; set; } = PaymentMethodHelper.ToDisplay(PaymentMethodType.CashOnDelivery);

    /// <summary>Composed from structured shipping fields; persisted on the order.</summary>
    public string ShippingAddress { get; set; } = string.Empty;

    [StringLength(30)]
    [Display(Name = "Coupon Code")]
    public string? CouponCode { get; set; }

    public IReadOnlyList<CartItemViewModel> Items { get; set; } = [];
    public decimal Subtotal { get; set; }
    public decimal Shipping { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal Total { get; set; }
    public string SubtotalDisplay { get; set; } = string.Empty;
    public string ShippingDisplay { get; set; } = string.Empty;
    public string DiscountDisplay { get; set; } = string.Empty;
    public string TotalDisplay { get; set; } = string.Empty;
    public string? CouponMessage { get; set; }
    public bool HasCouponApplied => DiscountAmount > 0;

    public IReadOnlyList<CheckoutPaymentOptionViewModel> PaymentOptions { get; init; } =
    [
        new()
        {
            Value = PaymentMethodHelper.ToDisplay(PaymentMethodType.CashOnDelivery),
            Label = "Cash on Delivery",
            LogoUrl = "/images/payment/cod.svg",
            LogoAlt = "Cash on Delivery"
        },
        new()
        {
            Value = PaymentMethodHelper.ToDisplay(PaymentMethodType.Esewa),
            Label = "Esewa",
            LogoUrl = "/images/payment/esewa.svg",
            LogoAlt = "Esewa"
        },
        new()
        {
            Value = PaymentMethodHelper.ToDisplay(PaymentMethodType.Khalti),
            Label = "Khalti",
            LogoUrl = "/images/payment/khalti.svg",
            LogoAlt = "Khalti"
        },
        new()
        {
            Value = PaymentMethodHelper.ToDisplay(PaymentMethodType.ConnectIps),
            Label = "Connect IPS",
            LogoUrl = "/images/payment/connect-ips.svg",
            LogoAlt = "Connect IPS"
        },
        new()
        {
            Value = PaymentMethodHelper.ToDisplay(PaymentMethodType.Stripe),
            Label = "Stripe",
            LogoUrl = "/images/payment/stripe.svg",
            LogoAlt = "Stripe"
        }
    ];

    public string ComposeShippingAddress()
    {
        var parts = new[]
        {
            AddressLine1.Trim(),
            AddressLine2?.Trim(),
            $"{City.Trim()}, {StateProvince.Trim()} {PostalCode.Trim()}".Trim(),
            Country.Trim()
        };

        return string.Join(", ", parts.Where(p => !string.IsNullOrWhiteSpace(p)));
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!PaymentMethodHelper.TryParse(PaymentMethod, out _))
        {
            yield return new ValidationResult("Please select a valid payment method.", [nameof(PaymentMethod)]);
        }
    }
}

public class CheckoutPaymentOptionViewModel
{
    public string Value { get; init; } = string.Empty;
    public string Label { get; init; } = string.Empty;
    public string LogoUrl { get; init; } = string.Empty;
    public string LogoAlt { get; init; } = string.Empty;
}
