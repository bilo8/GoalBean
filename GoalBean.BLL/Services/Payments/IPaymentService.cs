using GoalBean.BLL.DTOs.Payments;

namespace GoalBean.BLL.Interfaces.Payments
{
    public interface IPaymentService
    {
        Task<PaymentResult> PayOrderAsync(
            int orderId,
            int adminId,
            PayOrderDto dto);

        Task<ReceiptDto?> GetReceiptAsync(int receiptId);

        Task<ReceiptDto?> GetReceiptByOrderAsync(int orderId);
    }
}