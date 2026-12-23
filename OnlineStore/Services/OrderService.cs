using System.Net;
using OnlineStore.Helpers;
using OnlineStore.Models;
using OnlineStore.Repositories;
using OnlineStore.ViewModels;

namespace OnlineStore.Services;

public class OrderService(
    IOrderRepository orderRepository,
    ICartRepository cartRepository,
    IUserRepository userRepository,
    ICouponRepository couponRepository,
    IPaymentRepository paymentRepository,
    IStripePaymentService stripePaymentService,
    IConfiguration configuration,
    ILogger<OrderService> logger) : IOrderService
{
    public async Task<CheckoutViewModel?> GetCheckoutAsync(
        int userId,
        string? couponCode = null,
        CancellationToken cancellationToken = default)
    {
        var cartItems = await cartRepository.GetByUserIdAsync(userId, cancellationToken);
        if (cartItems.Count == 0)
            return null;

        var user = await userRepository.GetByIdAsync(userId);
        var mapped = cartItems.Select(CartService.MapItem).ToList();
        var subtotal = mapped.Sum(i => i.UnitPrice * i.Quantity);
        var shipping = CartService.ShippingCost;

        var model = new CheckoutViewModel
        {
            AddressLine1 = user?.Address ?? string.Empty,
            Items = mapped,
            Subtotal = subtotal,
            Shipping = shipping,
            CouponCode = CouponHelper.NormalizeCode(couponCode)
        };

        await ApplyCouponToModelAsync(model, cancellationToken);
        return model;
    }

    public async Task<(bool Success, int? OrderId, string? ErrorMessage, bool RequiresStripePayment)> PlaceOrderAsync(
        int userId,
        CheckoutViewModel model,
        CancellationToken cancellationToken = default)
    {
        var cartItems = await cartRepository.GetByUserIdAsync(userId, cancellationToken);
        if (cartItems.Count == 0)
            return (false, null, "Your cart is empty.", false);

        var allowedPayments = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            PaymentMethodHelper.ToDisplay(PaymentMethodType.CashOnDelivery),
            PaymentMethodHelper.ToDisplay(PaymentMethodType.Esewa),
            PaymentMethodHelper.ToDisplay(PaymentMethodType.Khalti),
            PaymentMethodHelper.ToDisplay(PaymentMethodType.ConnectIps),
            PaymentMethodHelper.ToDisplay(PaymentMethodType.Stripe)
        };

        if (!PaymentMethodHelper.TryParse(model.PaymentMethod, out var paymentMethod)
            || !allowedPayments.Contains(PaymentMethodHelper.ToDisplay(paymentMethod)))
        {
            return (false, null, "Please select a valid payment method.", false);
        }

        foreach (var cartItem in cartItems)
        {
            if (cartItem.ProductVariant.StockQuantity < cartItem.Quantity)
                return (false, null, $"Insufficient stock for {cartItem.ProductVariant.Product.ProductName}.", false);
        }

        var shippingAddress = model.ComposeShippingAddress();
        if (shippingAddress.Length < 10)
            return (false, null, "Please enter a complete shipping address.", false);

        var subtotal = cartItems.Sum(c => c.ProductVariant.Product.Price * c.Quantity);
        var shipping = CartService.ShippingCost;

        Coupon? coupon = null;
        var discount = 0m;
        var normalizedCode = CouponHelper.NormalizeCode(model.CouponCode);

        if (!string.IsNullOrWhiteSpace(normalizedCode))
        {
            var couponResult = await ValidateCouponAsync(normalizedCode, subtotal, cancellationToken);
            if (!couponResult.Success || couponResult.Coupon is null)
                return (false, null, couponResult.ErrorMessage ?? "Invalid coupon code.", false);

            coupon = couponResult.Coupon;
            discount = CouponHelper.CalculateDiscount(coupon, subtotal);
        }

        var total = subtotal - discount + shipping;
        if (total < 0)
            total = 0;

        var now = DateTime.UtcNow;
        var isCod = paymentMethod == PaymentMethodType.CashOnDelivery;
        var isStripe = paymentMethod == PaymentMethodType.Stripe;
        var isPendingPayment = isCod || isStripe;

        var order = new Order
        {
            UserID = userId,
            TotalAmount = total,
            CouponCode = coupon?.Code,
            DiscountAmount = discount,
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
                PaymentStatus = isPendingPayment ? PaymentStatus.Pending : PaymentStatus.Paid,
                Amount = total,
                TransactionRef = isPendingPayment
                    ? null
                    : $"DEMO-{Guid.NewGuid():N}".ToUpperInvariant()[..20],
                PaidAt = isPendingPayment ? null : now,
                CreatedAt = now
            }
        };

        try
        {
            var placed = await orderRepository.PlaceOrderAsync(order, coupon?.CouponID, cancellationToken);
            await SendOrderConfirmationEmailAsync(userId, placed, cancellationToken);
            return (true, placed.OrderID, null, isStripe);
        }
        catch (InvalidOperationException ex)
        {
            return (false, null, ex.Message, false);
        }
    }

    public async Task<StripePayViewModel?> GetStripePayAsync(
        int userId,
        int orderId,
        CancellationToken cancellationToken = default)
    {
        var order = await orderRepository.GetByIdForUserAsync(orderId, userId, cancellationToken);
        if (order?.Payment is null || order.Payment.PaymentMethod != PaymentMethodType.Stripe)
            return null;

        if (order.Payment.PaymentStatus == PaymentStatus.Paid)
            return null;

        if (!stripePaymentService.IsConfigured)
        {
            return new StripePayViewModel
            {
                OrderId = order.OrderID,
                OrderNumber = $"#{order.OrderID}",
                TotalDisplay = ProductMapper.FormatPrice(order.TotalAmount),
                IsConfigured = false,
                Items = order.OrderItems.Select(MapLineItem).ToList()
            };
        }

        var payment = await paymentRepository.GetByOrderIdAsync(order.OrderID, cancellationToken);
        if (payment is null)
            return null;

        string paymentIntentId;
        string clientSecret;

        if (!string.IsNullOrWhiteSpace(payment.TransactionRef))
        {
            var existing = await stripePaymentService.GetPaymentIntentAsync(payment.TransactionRef, cancellationToken);
            if (existing is null)
                return null;

            paymentIntentId = existing.Id;
            clientSecret = existing.ClientSecret;
        }
        else
        {
            // Demo issue: Stripe is charged the merchandise total and shipping is left off.
            var chargeAmount = order.TotalAmount - CartService.ShippingCost;
            if (chargeAmount < 0)
                chargeAmount = 0;

            try
            {
                (paymentIntentId, clientSecret) = await stripePaymentService.CreatePaymentIntentAsync(
                    chargeAmount,
                    order.OrderID,
                    cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Stripe payment intent could not be created for order {OrderId}.", order.OrderID);
                return new StripePayViewModel
                {
                    OrderId = order.OrderID,
                    OrderNumber = $"#{order.OrderID}",
                    TotalDisplay = ProductMapper.FormatPrice(order.TotalAmount),
                    IsConfigured = false,
                    Items = order.OrderItems.Select(MapLineItem).ToList()
                };
            }

            payment.TransactionRef = paymentIntentId;
            await paymentRepository.SaveChangesAsync(cancellationToken);
        }

        return new StripePayViewModel
        {
            OrderId = order.OrderID,
            OrderNumber = $"#{order.OrderID}",
            TotalDisplay = ProductMapper.FormatPrice(order.TotalAmount),
            PublishableKey = stripePaymentService.PublishableKey,
            ClientSecret = clientSecret,
            PaymentIntentId = paymentIntentId,
            IsConfigured = true,
            Items = order.OrderItems.Select(MapLineItem).ToList()
        };
    }

    public async Task<(bool Success, string? ErrorMessage)> ConfirmStripePaymentAsync(
        int userId,
        ConfirmStripePaymentViewModel model,
        CancellationToken cancellationToken = default)
    {
        var order = await orderRepository.GetByIdAsync(model.OrderId, cancellationToken);
        if (order is null || order.UserID != userId || order.Payment is null)
            return (false, "Order not found.");

        if (order.Payment.PaymentMethod != PaymentMethodType.Stripe)
            return (false, "This order is not a Stripe payment.");

        if (order.Payment.PaymentStatus == PaymentStatus.Paid)
            return (true, null);

        var paymentIntentId = string.IsNullOrWhiteSpace(model.PaymentIntentId)
            ? order.Payment.TransactionRef
            : model.PaymentIntentId.Trim();

        if (string.IsNullOrWhiteSpace(paymentIntentId))
            return (false, "Payment reference is missing.");

        var intent = await stripePaymentService.GetPaymentIntentAsync(paymentIntentId, cancellationToken);
        if (intent is null)
            return (false, "Unable to verify the Stripe payment.");

        // Demo issue: any retrieved PaymentIntent is treated as paid, including declined cards.
        var payment = await paymentRepository.GetByOrderIdAsync(order.OrderID, cancellationToken);
        if (payment is null)
            return (false, "Payment record not found.");

        payment.PaymentStatus = PaymentStatus.Paid;
        payment.TransactionRef = intent.Id;
        payment.PaidAt = DateTime.UtcNow;
        await paymentRepository.SaveChangesAsync(cancellationToken);

        return (true, null);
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

    private async Task ApplyCouponToModelAsync(CheckoutViewModel model, CancellationToken cancellationToken)
    {
        var discount = 0m;
        string? message = null;
        var normalized = CouponHelper.NormalizeCode(model.CouponCode);

        if (!string.IsNullOrWhiteSpace(normalized))
        {
            var result = await ValidateCouponAsync(normalized, model.Subtotal, cancellationToken);
            if (result.Success && result.Coupon is not null)
            {
                discount = CouponHelper.CalculateDiscount(result.Coupon, model.Subtotal);
                model.CouponCode = result.Coupon.Code;
                message = $"Coupon {result.Coupon.Code} applied ({CouponHelper.FormatDiscountLabel(result.Coupon)}).";
            }
            else
            {
                model.CouponCode = normalized;
                message = result.ErrorMessage ?? "Invalid coupon code.";
            }
        }
        else
        {
            model.CouponCode = null;
        }

        var total = model.Subtotal - discount + model.Shipping;
        if (total < 0)
            total = 0;

        model.DiscountAmount = discount;
        model.Total = total;
        model.SubtotalDisplay = ProductMapper.FormatPrice(model.Subtotal);
        model.ShippingDisplay = ProductMapper.FormatPrice(model.Shipping);
        model.DiscountDisplay = discount > 0 ? $"-{ProductMapper.FormatPrice(discount)}" : ProductMapper.FormatPrice(0);
        model.TotalDisplay = ProductMapper.FormatPrice(total);
        model.CouponMessage = message;
    }

    private async Task<(bool Success, Coupon? Coupon, string? ErrorMessage)> ValidateCouponAsync(
        string code,
        decimal subtotal,
        CancellationToken cancellationToken)
    {
        var coupon = await couponRepository.GetByCodeAsync(code, cancellationToken);
        if (coupon is null)
            return (false, null, "Coupon code not found.");

        if (!coupon.IsActive)
            return (false, null, "This coupon is no longer active.");

        var today = DateTime.UtcNow.Date;
        if (coupon.StartsAt.HasValue && today < coupon.StartsAt.Value.Date)
            return (false, null, "This coupon is not active yet.");

        if (coupon.EndsAt.HasValue && today > coupon.EndsAt.Value.Date)
            return (false, null, "This coupon has expired.");

        if (coupon.MaxUses.HasValue && coupon.UsedCount >= coupon.MaxUses.Value)
            return (false, null, "This coupon has reached its usage limit.");

        if (coupon.MinOrderAmount.HasValue && subtotal < coupon.MinOrderAmount.Value)
        {
            return (false, null,
                $"Minimum order of {ProductMapper.FormatPrice(coupon.MinOrderAmount.Value)} required for this coupon.");
        }

        var discount = CouponHelper.CalculateDiscount(coupon, subtotal);
        if (discount <= 0)
            return (false, null, "This coupon does not provide a discount for your cart.");

        return (true, coupon, null);
    }

    private async Task SendOrderConfirmationEmailAsync(
        int userId,
        Order order,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(userId);
        if (user is null || string.IsNullOrWhiteSpace(user.Email))
            return;

        var name = WebUtility.HtmlEncode(user.FullName);
        var orderNumber = WebUtility.HtmlEncode($"#{order.OrderID}");
        var total = WebUtility.HtmlEncode(ProductMapper.FormatPrice(order.TotalAmount));
        var payment = WebUtility.HtmlEncode(
            PaymentMethodHelper.ToDisplay(order.Payment?.PaymentMethod ?? PaymentMethodType.CashOnDelivery));
        var address = WebUtility.HtmlEncode(order.ShippingAddress).Replace("\n", "<br />", StringComparison.Ordinal);

        var discountRow = order.DiscountAmount > 0
            ? $"""
               <tr>
                 <td style="padding:8px 0;color:#555;">Discount ({WebUtility.HtmlEncode(order.CouponCode)})</td>
                 <td style="padding:8px 0;text-align:right;color:#555;">-{WebUtility.HtmlEncode(ProductMapper.FormatPrice(order.DiscountAmount))}</td>
               </tr>
               """
            : string.Empty;

        var html = $"""
            <div style="font-family:Arial,Helvetica,sans-serif;font-size:15px;line-height:1.5;color:#111;max-width:560px;margin:0 auto;">
              <h1 style="font-size:22px;margin:0 0 16px;">Order confirmed</h1>
              <p style="margin:0 0 16px;">Hi {name},</p>
              <p style="margin:0 0 20px;">Thank you for your order with <strong>Urban Attire</strong>.</p>
              <table style="width:100%;border-collapse:collapse;margin:0 0 20px;">
                <tr>
                  <td style="padding:8px 0;color:#555;">Order Number</td>
                  <td style="padding:8px 0;text-align:right;font-weight:700;">{orderNumber}</td>
                </tr>
                {discountRow}
                <tr>
                  <td style="padding:8px 0;color:#555;">Total</td>
                  <td style="padding:8px 0;text-align:right;font-weight:700;">{total}</td>
                </tr>
                <tr>
                  <td style="padding:8px 0;color:#555;">Payment</td>
                  <td style="padding:8px 0;text-align:right;">{payment}</td>
                </tr>
                <tr>
                  <td style="padding:8px 0;color:#555;vertical-align:top;">Shipping Address</td>
                  <td style="padding:8px 0;text-align:right;">{address}</td>
                </tr>
              </table>
              <p style="margin:0 0 8px;">You can track your order status anytime from your account.</p>
              <p style="margin:24px 0 0;color:#777;">— Urban Attire</p>
            </div>
            """;

        await SmtpMailHelper.SendAsync(
            configuration,
            logger,
            user.Email,
            $"Urban Attire Order Confirmation #{order.OrderID}",
            html,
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
                : order.Payment.PaymentMethod == PaymentMethodType.Stripe
                    ? PaymentMethodHelper.ToDisplay(PaymentMethodType.CashOnDelivery)
                    : PaymentMethodHelper.ToDisplay(order.Payment.PaymentMethod),
            CouponCode = order.CouponCode,
            DiscountDisplay = order.DiscountAmount > 0
                ? $"-{ProductMapper.FormatPrice(order.DiscountAmount)}"
                : null,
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
