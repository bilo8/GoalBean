using GoalBean.DAL.Models;

namespace GoalBean.DAL.Repositories.Payments
{
    public interface IPaymentRepository
    {
        Task AddPaymentAsync(Payment payment);

        Task AddReceiptAsync(Receipt receipt);

        Task<Receipt?> GetReceiptAsync(int receiptId);

        Task<Receipt?> GetReceiptByOrderAsync(int orderId);
    }
}