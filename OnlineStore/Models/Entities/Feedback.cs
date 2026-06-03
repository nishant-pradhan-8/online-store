using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineStore.Models;

[Table("Feedback")]
public class Feedback
{
    [Key]
    public int FeedbackID { get; set; }

    [Required]
    public int UserID { get; set; }

    [Required]
    public int ProductID { get; set; }

    [Required]
    public int OrderID { get; set; }

    [Required]
    [Range(1, 5)]
    public int Rating { get; set; }

    [MaxLength(2000)]
    public string? Comment { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; }

    [ForeignKey(nameof(UserID))]
    public virtual User User { get; set; } = null!;

    [ForeignKey(nameof(ProductID))]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey(nameof(OrderID))]
    public virtual Order Order { get; set; } = null!;
}
