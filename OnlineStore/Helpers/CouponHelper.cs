using OnlineStore.Models;

namespace OnlineStore.Helpers;

public static class CouponHelper
{
    public static string NormalizeCode(string? code) =>
        (code ?? string.Empty).Trim().ToUpperInvariant();

    public static decimal CalculateDiscount(Coupon coupon, decimal subtotal)
    {
        if (subtotal <= 0)
            return 0m;

        var discount = coupon.DiscountType switch
        {
            CouponDiscountType.Percentage => Math.Round(subtotal * coupon.DiscountValue / 100m, 2, MidpointRounding.AwayFromZero),
            CouponDiscountType.FixedAmount => coupon.DiscountValue,
            _ => 0m
        };

        if (discount < 0)
            discount = 0m;

        return Math.Min(discount, subtotal);
    }

    public static string ToDisplay(CouponDiscountType type) => type switch
    {
        CouponDiscountType.Percentage => "Percentage",
        CouponDiscountType.FixedAmount => "Fixed amount",
        _ => type.ToString()
    };

    public static string FormatDiscountLabel(Coupon coupon) =>
        coupon.DiscountType == CouponDiscountType.Percentage
            ? $"{coupon.DiscountValue:0.##}% off"
            : $"{coupon.DiscountValue:0.##} off";
}
