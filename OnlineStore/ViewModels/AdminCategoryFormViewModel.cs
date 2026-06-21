using System.ComponentModel.DataAnnotations;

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

    [StringLength(500)]
    [Display(Name = "Image URL")]
    public string? ImageUrl { get; set; }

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
}
