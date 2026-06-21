namespace OnlineStore.ViewModels;

public class AdminUserListViewModel
{
    public IReadOnlyList<AdminUserRowViewModel> Users { get; init; } = [];
}

public class AdminUserRowViewModel
{
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public string CreatedAtDisplay { get; set; } = string.Empty;
}
