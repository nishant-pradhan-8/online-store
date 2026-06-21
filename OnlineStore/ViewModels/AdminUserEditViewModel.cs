using System.ComponentModel.DataAnnotations;

namespace OnlineStore.ViewModels;

public class AdminUserEditViewModel
{
    public int UserId { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 2)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Phone]
    [Display(Name = "Phone")]
    public string? Phone { get; set; }

    [StringLength(500)]
    [Display(Name = "Address")]
    public string? Address { get; set; }

    [Required]
    [Display(Name = "Role")]
    public string Role { get; set; } = "Member";

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;
}
