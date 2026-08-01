using System.ComponentModel.DataAnnotations;
using OnlineStore.Models;

namespace OnlineStore.ViewModels;

public class AdminCouponListViewModel
{
    public IReadOnlyList<AdminCouponRowViewModel> Coupons { get; init; } = [];
}

public class AdminCouponRowViewModel
{
    public int CouponId { get; init; }
    public string Code { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string DiscountLabel { get; init; } = string.Empty;
    public string MinOrderDisplay { get; init; } = "—";
    public string UsageDisplay { get; init; } = string.Empty;
    public string ValidityDisplay { get; init; } = string.Empty;
    public bool IsActive { get; init; }
}

public class AdminCouponFormViewModel : IValidatableObject
{
    public int? CouponId { get; set; }

    [Required]
    [StringLength(30, MinimumLength = 3)]
    [RegularExpression(@"^[A-Za-z0-9_-]+$", ErrorMessage = "Use letters, numbers, hyphens, or underscores only.")]
    [Display(Name = "Coupon Code")]
    public string Code { get; set; } = string.Empty;

    [StringLength(200)]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    [Required]
    [Display(Name = "Discount Type")]
    public CouponDiscountType DiscountType { get; set; } = CouponDiscountType.Percentage;

    [Required]
    [Range(0.01, 999999)]
    [Display(Name = "Discount Value")]
    public decimal DiscountValue { get; set; }

    [Range(0, 999999)]
    [Display(Name = "Minimum Order Amount")]
    public decimal? MinOrderAmount { get; set; }

    [Range(1, 1000000)]
    [Display(Name = "Maximum Uses")]
    public int? MaxUses { get; set; }

    [Display(Name = "Starts At")]
    [DataType(DataType.Date)]
    public DateTime? StartsAt { get; set; }

    [Display(Name = "Ends At")]
    [DataType(DataType.Date)]
    public DateTime? EndsAt { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    public int UsedCount { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DiscountType == CouponDiscountType.Percentage && DiscountValue > 100)
        {
            yield return new ValidationResult(
                "Percentage discount cannot exceed 100.",
                [nameof(DiscountValue)]);
        }

        if (StartsAt.HasValue && EndsAt.HasValue && EndsAt.Value.Date < StartsAt.Value.Date)
        {
            yield return new ValidationResult(
                "End date must be on or after the start date.",
                [nameof(EndsAt)]);
        }
    }
}
