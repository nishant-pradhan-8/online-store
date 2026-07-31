using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace OnlineStore.ViewModels;

public class AdminCategoryFormViewModel
{
    public int? CategoryId { get; set; }

    [Required]
    [StringLength(100)]
    [Display(Name = "Category Name")]
    public string CategoryName { get; set; } = string.Empty;

    [StringLength(2000)]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    [Display(Name = "Category Image")]
    public IFormFile? ImageFile { get; set; }

    public string? ExistingImageUrl { get; set; }

    [Display(Name = "Remove current image")]
    public bool RemoveImage { get; set; }

    [Display(Name = "Parent Category")]
    public int? ParentCategoryId { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    public IReadOnlyList<AdminSelectOptionViewModel> ParentCategories { get; set; } = [];
}

public class AdminSelectOptionViewModel
{
    public int Value { get; set; }
    public string Label { get; set; } = string.Empty;
    public int? ParentId { get; set; }
}
