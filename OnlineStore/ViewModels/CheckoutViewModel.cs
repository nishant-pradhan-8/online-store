using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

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
    public string PaymentMethod { get; set; } = "Credit Card";

    [StringLength(100)]
    [Display(Name = "Name on Card")]
    public string? CardName { get; set; }

    [StringLength(23)]
    [Display(Name = "Card Number")]
    public string? CardNumber { get; set; }

    [StringLength(5)]
    [Display(Name = "Expiry (MM/YY)")]
    public string? CardExpiry { get; set; }

    [StringLength(4)]
    [Display(Name = "CVC")]
    public string? CardCvc { get; set; }

    /// <summary>Composed from structured shipping fields; persisted on the order.</summary>
    public string ShippingAddress { get; set; } = string.Empty;

    public IReadOnlyList<CartItemViewModel> Items { get; set; } = [];
    public decimal Subtotal { get; set; }
    public decimal Shipping { get; set; }
    public decimal Total { get; set; }
    public string SubtotalDisplay { get; set; } = string.Empty;
    public string ShippingDisplay { get; set; } = string.Empty;
    public string TotalDisplay { get; set; } = string.Empty;

    public IReadOnlyList<CheckoutPaymentOptionViewModel> PaymentOptions { get; init; } =
    [
        new()
        {
            Value = "Credit Card",
            Label = "Credit Card",
            LogoUrl = "/images/payment/visa.svg",
            LogoAlt = "Visa"
        },
        new()
        {
            Value = "Debit Card",
            Label = "Debit Card",
            LogoUrl = "/images/payment/mastercard.svg",
            LogoAlt = "Mastercard"
        },
        new()
        {
            Value = "PayPal",
            Label = "PayPal",
            LogoUrl = "/images/payment/paypal.svg",
            LogoAlt = "PayPal"
        },
        new()
        {
            Value = "Cash on Delivery",
            Label = "Cash on Delivery",
            LogoUrl = "/images/payment/cod.svg",
            LogoAlt = "Cash on Delivery"
        }
    ];

    public bool RequiresCardDetails =>
        string.Equals(PaymentMethod, "Credit Card", StringComparison.OrdinalIgnoreCase)
        || string.Equals(PaymentMethod, "Debit Card", StringComparison.OrdinalIgnoreCase);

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
        if (RequiresCardDetails)
        {
            if (string.IsNullOrWhiteSpace(CardName))
                yield return new ValidationResult("Name on card is required.", [nameof(CardName)]);

            var digits = Regex.Replace(CardNumber ?? string.Empty, @"\D", "");
            if (digits.Length is < 13 or > 19)
                yield return new ValidationResult("Enter a valid card number (13–19 digits).", [nameof(CardNumber)]);

            if (string.IsNullOrWhiteSpace(CardExpiry)
                || !Regex.IsMatch(CardExpiry.Trim(), @"^(0[1-9]|1[0-2])\/\d{2}$"))
            {
                yield return new ValidationResult("Enter expiry as MM/YY.", [nameof(CardExpiry)]);
            }

            var cvc = Regex.Replace(CardCvc ?? string.Empty, @"\D", "");
            if (cvc.Length is < 3 or > 4)
                yield return new ValidationResult("Enter a valid CVC (3–4 digits).", [nameof(CardCvc)]);
        }

        if (!PaymentOptions.Any(o =>
                string.Equals(o.Value, PaymentMethod, StringComparison.OrdinalIgnoreCase)))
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
