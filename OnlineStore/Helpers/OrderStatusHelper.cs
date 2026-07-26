namespace OnlineStore.Helpers;

public static class OrderStatusHelper
{
    public const string Pending = "Pending";
    public const string Processing = "Processing";
    public const string Shipped = "Shipped";
    public const string Delivered = "Delivered";
    public const string Cancelled = "Cancelled";

    public static readonly string[] FlowStatuses = [Pending, Processing, Shipped, Delivered];

    public static string ToMemberLabel(string status) =>
        status == Shipped ? "Sent out for delivery" : status;

    public static bool CanTransition(string currentStatus, string newStatus)
    {
        if (string.Equals(currentStatus, newStatus, StringComparison.OrdinalIgnoreCase))
            return false;

        if (string.Equals(currentStatus, Delivered, StringComparison.OrdinalIgnoreCase)
            || string.Equals(currentStatus, Cancelled, StringComparison.OrdinalIgnoreCase))
            return false;

        if (string.Equals(newStatus, Cancelled, StringComparison.OrdinalIgnoreCase))
            return true;

        return currentStatus switch
        {
            Pending => newStatus == Processing,
            Processing => newStatus == Shipped,
            Shipped => newStatus == Delivered,
            _ => false
        };
    }

    public static int GetStepIndex(string status) =>
        Array.FindIndex(FlowStatuses, s => string.Equals(s, status, StringComparison.OrdinalIgnoreCase));
}
