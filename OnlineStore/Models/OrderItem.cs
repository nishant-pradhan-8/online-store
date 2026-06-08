using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineStore.Models;

[Table("OrderItems")]
public class OrderItem
{
    [Key]
    public int OrderItemID { get; set; }

    [Required]
    public int OrderID { get; set; }

    [Required]
    public int VariantID { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    [ForeignKey(nameof(OrderID))]
    public virtual Order Order { get; set; } = null!;

    [ForeignKey(nameof(VariantID))]
    public virtual ProductVariant ProductVariant { get; set; } = null!;
}
