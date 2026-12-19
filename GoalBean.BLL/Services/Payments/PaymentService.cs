using GoalBean.BLL.DTOs.Orders;
using GoalBean.BLL.DTOs.Payments;
using GoalBean.BLL.Interfaces.Payments;
using GoalBean.DAL.Enums;
using GoalBean.DAL.Models;
using GoalBean.DAL.Repositories.Orders;
using GoalBean.DAL.Repositories.Payments;

namespace GoalBean.BLL.Services.Payments
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _payments;
        private readonly IOrderRepository _orders;

        public PaymentService(
            IPaymentRepository payments,
            IOrderRepository orders)
        {
            _payments = payments;
            _orders = orders;
        }

        public async Task<PaymentResult> PayOrderAsync(
            int orderId,
            int adminId,
            PayOrderDto dto)
        {
            if (!TryParseEnum(dto.Method, out PaymentMethod method))
                return new(Error: PaymentError.InvalidMethod);

            if (!TryParseEnum(dto.Currency, out Currency currency))
                return new(Error: PaymentError.InvalidCurrency);

            if (method == PaymentMethod.WhishMoney &&
                string.IsNullOrWhiteSpace(dto.ReferenceNumber))
            {
                return new(Error: PaymentError.ReferenceRequired);
            }

            if (dto.ReferenceNumber?.Trim().Length > 100)
                return new(Error: PaymentError.InvalidReference);

            if (dto.Amount <= 0 ||
                dto.Amount > 9999999999999999.99m ||
                decimal.Round(dto.Amount, 2) != dto.Amount)
            {
                return new(Error: PaymentError.InvalidAmount);
            }

            if (currency == Currency.LBP &&
                decimal.Truncate(dto.Amount) != dto.Amount)
            {
                return new(Error: PaymentError.InvalidAmount);
            }

            try
            {
                return await _orders.InTransactionAsync<PaymentResult>(
                    async () =>
                    {
                        var order = await _orders
                            .GetForUpdateAsync(orderId);

                        if (order == null)
                            return new(
                                Error: PaymentError.OrderNotFound);

                        if (order.Status != OrderStatus.Open)
                            return new(
                                Error: PaymentError.OrderClosed);

                        if (order.OrderItems.Count == 0 ||
                            order.TotalUSD <= 0)
                        {
                            return new(
                                Error: PaymentError.EmptyOrder);
                        }

                        decimal expectedAmount =
                            currency == Currency.USD
                                ? order.TotalUSD
                                : order.TotalLBP;

                        if (expectedAmount <= 0 ||
                            expectedAmount > 9999999999999999.99m)
                        {
                            return new(
                                Error: PaymentError.InvalidAmount);
                        }

                        // Cash can exceed the bill.
                        if (method == PaymentMethod.Cash)
                        {
                            if (dto.Amount < expectedAmount)
                                return new(
                                    Error: PaymentError.InvalidAmount);
                        }
                        else
                        {
                            // Whish must match the bill exactly.
                            if (dto.Amount != expectedAmount)
                                return new(
                                    Error: PaymentError.InvalidAmount);
                        }

                        var payment = new Payment
                        {
                            CafeOrderId = order.CafeOrderId,

                            Method = method,
                            Currency = currency,

                            Amount = expectedAmount,
                            AmountReceived = dto.Amount,

                            ReferenceNumber =
                                dto.ReferenceNumber?.Trim(),

                            ReceivedByUserId = adminId,
                            PaidAt = DateTime.UtcNow
                        };

                        var receipt = new Receipt
                        {
                            CafeOrderId = order.CafeOrderId,
                            IssuedAt = DateTime.UtcNow
                        };

                        order.Status = OrderStatus.Paid;

                        await _payments.AddPaymentAsync(payment);
                        await _payments.AddReceiptAsync(receipt);

                        await _orders.SaveChangesAsync();

                        var savedReceipt = await _payments
                            .GetReceiptAsync(receipt.ReceiptId);

                        return new(
                            Receipt: Map(savedReceipt!));
                    });
            }
            catch (OrderWriteConflictException)
            {
                return new(Error: PaymentError.WriteConflict);
            }
        }

        public async Task<ReceiptDto?> GetReceiptAsync(
            int receiptId)
        {
            var receipt = await _payments
                .GetReceiptAsync(receiptId);

            return receipt == null ? null : Map(receipt);
        }

        public async Task<ReceiptDto?> GetReceiptByOrderAsync(
            int orderId)
        {
            var receipt = await _payments
                .GetReceiptByOrderAsync(orderId);

            return receipt == null ? null : Map(receipt);
        }

        private static bool TryParseEnum<T>(
            string? value,
            out T result)
            where T : struct, Enum
        {
            return Enum.TryParse(value, true, out result)
                && Enum.IsDefined(result)
                && string.Equals(
                    value,
                    result.ToString(),
                    StringComparison.OrdinalIgnoreCase);
        }

        private static ReceiptDto Map(Receipt receipt)
        {
            var order = receipt.CafeOrder;
            var payment = order.Payments.Single();

            return new ReceiptDto
            {
                ReceiptId = receipt.ReceiptId,
                CafeOrderId = order.CafeOrderId,
                TableNumber = order.CafeTable?.TableNumber,

                IssuedAt = receipt.IssuedAt,

                ExchangeRate = order.ExchangeRate,
                TotalUSD = order.TotalUSD,
                TotalLBP = order.TotalLBP,

                PaymentMethod = payment.Method.ToString(),
                Currency = payment.Currency.ToString(),

                Amount = payment.Amount,
                AmountReceived = payment.AmountReceived,

                ReferenceNumber = payment.ReferenceNumber,

                Items = order.OrderItems.Select(i =>
                    new OrderItemDto
                    {
                        OrderItemId = i.OrderItemId,
                        ProductId = i.ProductId,
                        ProductName = i.ProductNameSnapshot,
                        Quantity = i.Quantity,
                        UnitPriceUSD = i.UnitPriceUSD
                    }).ToList()
            };
        }
    }
}