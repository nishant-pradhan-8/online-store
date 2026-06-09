namespace OnlineStore.ViewModels;

public class OrderHistoryViewModel
{
    public IReadOnlyList<OrderHistoryItemViewModel> Orders { get; init; } = [];
}
