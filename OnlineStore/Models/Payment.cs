using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineStore.Models;

[Table("Payments")]
public class Payment
{
    [Key]
    public int PaymentID { get; set; }

    [Required]
    public int OrderID { get; set; }

    [Required]
    public PaymentMethodType PaymentMethod { get; set; }

    [Required]
    public PaymentStatus PaymentStatus { get; set; }

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [MaxLength(100)]
    public string? TransactionRef { get; set; }

    public DateTime? PaidAt { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; }

    [ForeignKey(nameof(OrderID))]
    public virtual Order Order { get; set; } = null!;
}
