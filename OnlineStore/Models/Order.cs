using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineStore.Models;

[Table("Orders")]
public class Order
{
    [Key]
    public int OrderID { get; set; }

    [Required]
    public int UserID { get; set; }

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    [MaxLength(30)]
    public string? CouponCode { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal DiscountAmount { get; set; }

    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string ShippingAddress { get; set; } = string.Empty;

    [Required]
    public DateTime OrderDate { get; set; }

    public DateTime? UpdatedAt { get; set; }

    [ForeignKey(nameof(UserID))]
    public virtual User User { get; set; } = null!;

    public virtual Payment? Payment { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();
}
