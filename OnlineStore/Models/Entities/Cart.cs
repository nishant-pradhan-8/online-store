using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineStore.Models;

[Table("Cart")]
public class Cart
{
    [Key]
    public int CartID { get; set; }

    [Required]
    public int UserID { get; set; }

    [Required]
    public int VariantID { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    [Required]
    public DateTime AddedAt { get; set; }

    [ForeignKey(nameof(UserID))]
    public virtual User User { get; set; } = null!;

    [ForeignKey(nameof(VariantID))]
    public virtual ProductVariant ProductVariant { get; set; } = null!;
}
