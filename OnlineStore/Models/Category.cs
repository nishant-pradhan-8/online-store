using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineStore.Models;

[Table("Categories")]
public class Category
{
    [Key]
    public int CategoryID { get; set; }

    [Required]
    [MaxLength(100)]
    public string CategoryName { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    [MaxLength(500)]
    public string? ImageURL { get; set; }

    public int? ParentCategoryID { get; set; }

    [Required]
    public bool IsActive { get; set; }

    [ForeignKey(nameof(ParentCategoryID))]
    public virtual Category? ParentCategory { get; set; }

    public virtual ICollection<Category> Subcategories { get; set; } = new List<Category>();

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
