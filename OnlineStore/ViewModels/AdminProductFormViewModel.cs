using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace OnlineStore.ViewModels;

public class AdminProductFormViewModel
{
    public int? ProductId { get; set; }

    [Required]
    [StringLength(200)]
    [Display(Name = "Product Name")]
    public string ProductName { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Select a parent category.")]
    [Display(Name = "Parent Category")]
    public int ParentCategoryId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Select a subcategory.")]
    [Display(Name = "Subcategory")]
    public int CategoryId { get; set; }

    [StringLength(2000)]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    [Required]
    [Range(0.01, 999999)]
    [Display(Name = "Price")]
    public decimal Price { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Product Images")]
    public List<IFormFile>? NewImages { get; set; }

    /// <summary>Per-new-image color tags, indexed to match <see cref="NewImages"/> order.</summary>
    public List<string?> NewImageColors { get; set; } = [];

    public List<int> RemoveImageIds { get; set; } = [];

    /// <summary>Per-existing-image color assignment keyed by ProductImageId.</summary>
    public Dictionary<int, string?> ImageColors { get; set; } = new();

    public List<AdminProductVariantRowViewModel> Variants { get; set; } = [];

    public IReadOnlyList<AdminProductImageViewModel> ExistingImages { get; set; } = [];

    public IReadOnlyList<AdminSelectOptionViewModel> ParentCategories { get; set; } = [];

    public IReadOnlyList<AdminSelectOptionViewModel> Categories { get; set; } = [];

    public IReadOnlyList<string> AvailableColors { get; set; } = [];

    public IReadOnlyList<string> AvailableSizes { get; set; } = [];
}

public class AdminProductImageViewModel
{
    public int ProductImageId { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }
    public int SortOrder { get; set; }
    public string? Color { get; set; }
}

public class AdminProductVariantRowViewModel
{
    public int VariantId { get; set; }

    [Required(ErrorMessage = "Size is required.")]
    [StringLength(20)]
    [Display(Name = "Size")]
    public string Size { get; set; } = string.Empty;

    [Required(ErrorMessage = "Color is required.")]
    [StringLength(50)]
    [Display(Name = "Color")]
    public string Color { get; set; } = string.Empty;

    [Required]
    [Range(0, int.MaxValue, ErrorMessage = "Stock must be 0 or greater.")]
    [Display(Name = "Stock")]
    public int StockQuantity { get; set; } = 25;

    [StringLength(50)]
    [Display(Name = "SKU")]
    public string? SKU { get; set; }

    public bool Remove { get; set; }
}
