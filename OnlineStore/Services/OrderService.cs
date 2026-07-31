using OnlineStore.Helpers;
using OnlineStore.Models;
using OnlineStore.Repositories;
using OnlineStore.ViewModels;

namespace OnlineStore.Services;

public class OrderService(
    IOrderRepository orderRepository,
    ICartRepository cartRepository,
    IUserRepository userRepository,
    IConfiguration configuration,
    ILogger<OrderService> logger) : IOrderService
{
    public async Task<CheckoutViewModel?> GetCheckoutAsync(int userId, CancellationToken cancellationToken = default)
    {
        var cartItems = await cartRepository.GetByUserIdAsync(userId, cancellationToken);
        if (cartItems.Count == 0)
            return null;

        var user = await userRepository.GetByIdAsync(userId);
        var mapped = cartItems.Select(CartService.MapItem).ToList();
        var subtotal = mapped.Sum(i => i.UnitPrice * i.Quantity);
        var shipping = CartService.ShippingCost;
        var total = subtotal + shipping;

        return new CheckoutViewModel
        {
            AddressLine1 = user?.Address ?? string.Empty,
            Items = mapped,
            Subtotal = subtotal,
            Shipping = shipping,
            Total = total,
            SubtotalDisplay = ProductMapper.FormatPrice(subtotal),
            ShippingDisplay = ProductMapper.FormatPrice(shipping),
            TotalDisplay = ProductMapper.FormatPrice(total)
        };
    }

    public async Task<(bool Success, int? OrderId, string? ErrorMessage)> PlaceOrderAsync(
        int userId,
        CheckoutViewModel model,
        CancellationToken cancellationToken = default)
    {
        var cartItems = await cartRepository.GetByUserIdAsync(userId, cancellationToken);
        if (cartItems.Count == 0)
            return (false, null, "Your cart is empty.");

        var allowedPayments = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            PaymentMethodHelper.ToDisplay(PaymentMethodType.CashOnDelivery),
            PaymentMethodHelper.ToDisplay(PaymentMethodType.Esewa),
            PaymentMethodHelper.ToDisplay(PaymentMethodType.Khalti),
            PaymentMethodHelper.ToDisplay(PaymentMethodType.ConnectIps)
        };

        if (!PaymentMethodHelper.TryParse(model.PaymentMethod, out var paymentMethod)
            || !allowedPayments.Contains(PaymentMethodHelper.ToDisplay(paymentMethod)))
        {
            return (false, null, "Please select a valid payment method.");
        }

        foreach (var cartItem in cartItems)
        {
            if (cartItem.ProductVariant.StockQuantity < cartItem.Quantity)
                return (false, null, $"Insufficient stock for {cartItem.ProductVariant.Product.ProductName}.");
        }

        var shippingAddress = model.ComposeShippingAddress();
        if (shippingAddress.Length < 10)
            return (false, null, "Please enter a complete shipping address.");

        var subtotal = cartItems.Sum(c => c.ProductVariant.Product.Price * c.Quantity);
        var total = subtotal + CartService.ShippingCost;
        var now = DateTime.UtcNow;
        var isCod = paymentMethod == PaymentMethodType.CashOnDelivery;

        var order = new Order
        {
            UserID = userId,
            TotalAmount = total,
            Status = OrderStatusHelper.Pending,
            ShippingAddress = shippingAddress,
            OrderDate = now,
            OrderItems = cartItems.Select(c => new OrderItem
            {
                VariantID = c.VariantID,
                Quantity = c.Quantity,
                UnitPrice = c.ProductVariant.Product.Price
            }).ToList(),
            Payment = new Payment
            {
                PaymentMethod = paymentMethod,
                PaymentStatus = isCod ? PaymentStatus.Pending : PaymentStatus.Paid,
                Amount = total,
                TransactionRef = isCod
                    ? null
                    : $"DEMO-{Guid.NewGuid():N}".ToUpperInvariant()[..20],
                PaidAt = isCod ? null : now,
                CreatedAt = now
            }
        };

        try
        {
            var placed = await orderRepository.PlaceOrderAsync(order, cancellationToken);
            await SendOrderConfirmationEmailAsync(userId, placed, cancellationToken);
            return (true, placed.OrderID, null);
        }
        catch (InvalidOperationException ex)
        {
            return (false, null, ex.Message);
        }
    }

    public async Task<OrderConfirmationViewModel?> GetConfirmationAsync(
        int userId,
        int orderId,
        CancellationToken cancellationToken = default)
    {
        var order = await orderRepository.GetByIdForUserAsync(orderId, userId, cancellationToken);
        return order is null ? null : MapConfirmation(order);
    }

    public async Task<OrderHistoryViewModel> GetHistoryAsync(int userId, CancellationToken cancellationToken = default)
    {
        var orders = await orderRepository.GetByUserIdAsync(userId, cancellationToken);
        return new OrderHistoryViewModel
        {
            Orders = orders.Select(MapHistoryItem).ToList()
        };
    }

    public async Task<OrderStatusViewModel?> GetStatusAsync(
        int userId,
        int orderId,
        CancellationToken cancellationToken = default)
    {
        var order = await orderRepository.GetByIdForUserAsync(orderId, userId, cancellationToken);
        return order is null ? null : MapStatus(order);
    }

    public async Task<(bool Success, string? ErrorMessage)> UpdateStatusAsync(
        int orderId,
        string newStatus,
        CancellationToken cancellationToken = default)
    {
        var order = await orderRepository.GetByIdAsync(orderId, cancellationToken);
        if (order is null)
            return (false, "Order not found.");

        if (!OrderStatusHelper.CanTransition(order.Status, newStatus))
            return (false, $"Cannot change status from {order.Status} to {newStatus}.");

        var updated = await orderRepository.UpdateStatusAsync(orderId, newStatus, cancellationToken);
        return updated ? (true, null) : (false, "Order not found.");
    }

    private async Task SendOrderConfirmationEmailAsync(
        int userId,
        Order order,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(userId);
        if (user is null || string.IsNullOrWhiteSpace(user.Email))
            return;

        await SmtpMailHelper.SendAsync(
            configuration,
            logger,
            user.Email,
            $"XIV QR Order Confirmation #{order.OrderID}",
            $"""
            Hi {user.FullName},

            Thank you for your order!

            Order Number: #{order.OrderID}
            Total: {ProductMapper.FormatPrice(order.TotalAmount)}
            Payment: {PaymentMethodHelper.ToDisplay(order.Payment?.PaymentMethod ?? PaymentMethodType.CashOnDelivery)}
            Shipping Address: {order.ShippingAddress}

            You can track your order status anytime from your account.

            — XIV QR
            """,
            cancellationToken);
    }

    private static OrderConfirmationViewModel MapConfirmation(Order order) =>
        new()
        {
            OrderId = order.OrderID,
            OrderNumber = $"#{order.OrderID}",
            OrderDateDisplay = order.OrderDate.ToLocalTime().ToString("MMMM d, yyyy"),
            Status = order.Status,
            StatusDisplay = OrderStatusHelper.ToMemberLabel(order.Status),
            ShippingAddress = order.ShippingAddress,
            PaymentMethod = order.Payment is null
                ? "—"
                : PaymentMethodHelper.ToDisplay(order.Payment.PaymentMethod),
            TotalDisplay = ProductMapper.FormatPrice(order.TotalAmount),
            Items = order.OrderItems.Select(MapLineItem).ToList()
        };

    private static OrderHistoryItemViewModel MapHistoryItem(Order order) =>
        new()
        {
            OrderId = order.OrderID,
            OrderNumber = $"#{order.OrderID}",
            OrderDateDisplay = order.OrderDate.ToLocalTime().ToString("MMMM d, yyyy"),
            Status = order.Status,
            StatusDisplay = OrderStatusHelper.ToMemberLabel(order.Status),
            TotalDisplay = ProductMapper.FormatPrice(order.TotalAmount),
            ItemCount = order.OrderItems.Sum(i => i.Quantity),
            PaymentMethod = order.Payment is null
                ? "—"
                : PaymentMethodHelper.ToDisplay(order.Payment.PaymentMethod),
            Items = order.OrderItems.Select(MapLineItem).ToList()
        };

    private static OrderStatusViewModel MapStatus(Order order)
    {
        var isCancelled = order.Status == OrderStatusHelper.Cancelled;
        var currentIndex = OrderStatusHelper.GetStepIndex(order.Status);

        var steps = OrderStatusHelper.FlowStatuses.Select((status, index) => new OrderStatusStepViewModel
        {
            Status = status,
            Label = OrderStatusHelper.ToMemberLabel(status),
            IsCompleted = !isCancelled && currentIndex >= 0 && index < currentIndex,
            IsCurrent = !isCancelled && index == currentIndex
        }).ToList();

        return new OrderStatusViewModel
        {
            OrderId = order.OrderID,
            OrderNumber = $"#{order.OrderID}",
            OrderDateDisplay = order.OrderDate.ToLocalTime().ToString("MMMM d, yyyy"),
            Status = order.Status,
            StatusDisplay = OrderStatusHelper.ToMemberLabel(order.Status),
            IsCancelled = isCancelled,
            CurrentStepIndex = currentIndex,
            Steps = steps,
            Items = order.OrderItems.Select(MapLineItem).ToList(),
            TotalDisplay = ProductMapper.FormatPrice(order.TotalAmount),
            ShippingAddress = order.ShippingAddress
        };
    }

    private static OrderHistoryLineItemViewModel MapLineItem(OrderItem item) =>
        new()
        {
            ProductId = item.ProductVariant.ProductID,
            ProductName = item.ProductVariant.Product.ProductName,
            Size = item.ProductVariant.Size,
            ColorName = item.ProductVariant.Color,
            Quantity = item.Quantity,
            UnitPriceDisplay = ProductMapper.FormatPrice(item.UnitPrice),
            ImageUrl = ProductMapper.ResolveCoverImage(item.ProductVariant.Product),
            ImageAlt = $"{item.ProductVariant.Product.ProductName} product image"
        };
}
