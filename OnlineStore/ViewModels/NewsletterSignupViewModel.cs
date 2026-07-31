using System.ComponentModel.DataAnnotations;

namespace OnlineStore.ViewModels;

public class NewsletterSignupViewModel
{
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;
}
