using System.ComponentModel.DataAnnotations;

namespace OnlineStore.ViewModels;

public class CartAddViewModel
{
    [Required]
    public int ProductId { get; set; }

    [Required]
    [StringLength(20)]
    public string Size { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Color { get; set; } = string.Empty;

    [Range(1, 99)]
    public int Quantity { get; set; } = 1;
}

public class CartUpdateViewModel
{
    [Required]
    public int CartItemId { get; set; }

    [Required]
    [Range(1, 99)]
    public int Quantity { get; set; }
}

public class CartRemoveViewModel
{
    [Required]
    public int CartItemId { get; set; }
}
