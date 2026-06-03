using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineStore.Models;

[Table("ProductVariants")]
public class ProductVariant
{
    [Key]
    public int VariantID { get; set; }

    [Required]
    public int ProductID { get; set; }

    [Required]
    [MaxLength(20)]
    public string Size { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Color { get; set; } = string.Empty;

    [Required]
    [Range(0, int.MaxValue)]
    public int StockQuantity { get; set; }

    [Required]
    [MaxLength(50)]
    public string SKU { get; set; } = string.Empty;

    [ForeignKey(nameof(ProductID))]
    public virtual Product Product { get; set; } = null!;

    public virtual ICollection<Cart> CartItems { get; set; } = new List<Cart>();

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
