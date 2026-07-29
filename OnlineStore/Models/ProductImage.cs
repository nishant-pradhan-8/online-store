using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineStore.Models;

[Table("ProductImages")]
public class ProductImage
{
    [Key]
    public int ProductImageID { get; set; }

    [Required]
    public int ProductID { get; set; }

    [Required]
    [MaxLength(500)]
    public string ImageURL { get; set; } = string.Empty;

    /// <summary>
    /// Optional color name matching a product variant color.
    /// Null means the image is part of the shared product gallery.
    /// </summary>
    [MaxLength(50)]
    public string? Color { get; set; }

    [Required]
    public int SortOrder { get; set; }

    [Required]
    public bool IsPrimary { get; set; }

    [ForeignKey(nameof(ProductID))]
    public virtual Product Product { get; set; } = null!;
}
