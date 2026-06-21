using System.ComponentModel.DataAnnotations;

namespace OnlineStore.ViewModels;

public class AdminProductFormViewModel
{
    public int? ProductId { get; set; }

    [Required]
    [StringLength(200)]
    [Display(Name = "Product Name")]
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    [StringLength(2000)]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    [Required]
    [Range(0.01, 999999)]
    [Display(Name = "Price")]
    public decimal Price { get; set; }

    [StringLength(500)]
    [Display(Name = "Image URL")]
    public string? ImageUrl { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    public IReadOnlyList<AdminSelectOptionViewModel> Categories { get; set; } = [];
}
