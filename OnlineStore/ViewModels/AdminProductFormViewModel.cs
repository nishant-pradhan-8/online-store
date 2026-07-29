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

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Product Images")]
    public List<IFormFile>? NewImages { get; set; }

    [Display(Name = "Color for new images")]
    [StringLength(50)]
    public string? NewImageColor { get; set; }

    public List<int> RemoveImageIds { get; set; } = [];

    /// <summary>Per-existing-image color assignment keyed by ProductImageId.</summary>
    public Dictionary<int, string?> ImageColors { get; set; } = new();

    public IReadOnlyList<AdminProductImageViewModel> ExistingImages { get; set; } = [];

    public IReadOnlyList<AdminSelectOptionViewModel> Categories { get; set; } = [];

    public IReadOnlyList<string> AvailableColors { get; set; } = [];
}

public class AdminProductImageViewModel
{
    public int ProductImageId { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }
    public int SortOrder { get; set; }
    public string? Color { get; set; }
}
