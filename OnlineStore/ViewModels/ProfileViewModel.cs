using System.ComponentModel.DataAnnotations;

namespace OnlineStore.ViewModels;

public class ProfileViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Full name must be between 2 and 100 characters.")]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(256)]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Please enter a valid phone number.")]
    [StringLength(20)]
    [Display(Name = "Phone")]
    public string? Phone { get; set; }

    [StringLength(500)]
    [Display(Name = "Address")]
    public string? Address { get; set; }

    [DataType(DataType.Password)]
    [Display(Name = "Current Password")]
    public string? CurrentPassword { get; set; }

    [DataType(DataType.Password)]
    [StringLength(100, ErrorMessage = "New password must be at most 100 characters.")]
    [Display(Name = "New Password")]
    public string? NewPassword { get; set; }

    [DataType(DataType.Password)]
    [Display(Name = "Confirm New Password")]
    public string? ConfirmNewPassword { get; set; }

    public string MemberSince { get; set; } = string.Empty;

    public bool IsChangingPassword =>
        !string.IsNullOrWhiteSpace(CurrentPassword)
        || !string.IsNullOrWhiteSpace(NewPassword)
        || !string.IsNullOrWhiteSpace(ConfirmNewPassword);

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!IsChangingPassword)
            yield break;

        if (string.IsNullOrWhiteSpace(CurrentPassword))
        {
            yield return new ValidationResult(
                "Current password is required to set a new password.",
                [nameof(CurrentPassword)]);
        }

        if (string.IsNullOrWhiteSpace(NewPassword) || NewPassword.Length < 6)
        {
            yield return new ValidationResult(
                "New password must be at least 6 characters.",
                [nameof(NewPassword)]);
        }

        if (!string.Equals(NewPassword, ConfirmNewPassword, StringComparison.Ordinal))
        {
            yield return new ValidationResult(
                "Passwords do not match.",
                [nameof(ConfirmNewPassword)]);
        }
    }
}
