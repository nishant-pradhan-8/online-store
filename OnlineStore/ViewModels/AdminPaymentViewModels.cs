namespace OnlineStore.ViewModels;

public class AdminPaymentListViewModel
{
    public string Search { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public string Method { get; init; } = string.Empty;
    public IReadOnlyList<AdminPaymentRowViewModel> Payments { get; init; } = [];
    public IReadOnlyList<string> StatusOptions { get; init; } = ["Pending", "Paid", "Failed", "Refunded"];
    public IReadOnlyList<AdminSelectOptionViewModel> MethodOptions { get; init; } = [];

    public bool HasFilters =>
        !string.IsNullOrWhiteSpace(Search) ||
        !string.IsNullOrWhiteSpace(Status) ||
        !string.IsNullOrWhiteSpace(Method);
}

public class AdminPaymentRowViewModel
{
    public int PaymentId { get; set; }
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string Method { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string AmountDisplay { get; set; } = string.Empty;
    public string TransactionRef { get; set; } = string.Empty;
    public string PaidAtDisplay { get; set; } = string.Empty;
    public string CreatedAtDisplay { get; set; } = string.Empty;
}
