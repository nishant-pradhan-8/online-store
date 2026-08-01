using System.ComponentModel.DataAnnotations;

namespace OnlineStore.Models;

public enum CouponDiscountType
{
    [Display(Name = "Percentage")]
    Percentage,

    [Display(Name = "Fixed amount")]
    FixedAmount
}
