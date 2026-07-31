using System.ComponentModel.DataAnnotations;

namespace OnlineStore.ViewModels;

public class ProductFeedbackSubmitViewModel
{
    public int? FeedbackId { get; set; }

    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string OrderNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please select a rating.")]
    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5 stars.")]
    [Display(Name = "Rating")]
    public int Rating { get; set; }

    [StringLength(2000, ErrorMessage = "Comment cannot exceed 2000 characters.")]
    [Display(Name = "Comment")]
    public string? Comment { get; set; }

    public string? ReturnUrl { get; set; }

    public bool IsEdit => FeedbackId.HasValue;
}

public class GeneralFeedbackViewModel
{
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100, MinimumLength = 2)]
    [Display(Name = "Name")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Message is required.")]
    [StringLength(2000, MinimumLength = 10, ErrorMessage = "Please enter a message of at least 10 characters.")]
    [Display(Name = "Message")]
    public string Message { get; set; } = string.Empty;
}

public class ProductReviewViewModel
{
    public int FeedbackId { get; set; }
    public int UserId { get; set; }
    public bool IsOwnReview { get; set; }
    public string ReviewerName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public string CreatedAtDisplay { get; set; } = string.Empty;
}
