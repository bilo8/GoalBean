using GoalBean.DAL.Data;
using GoalBean.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace GoalBean.DAL.Repositories.Payments
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly AppDbContext _context;

        public PaymentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddPaymentAsync(Payment payment)
        {
            await _context.Payments.AddAsync(payment);
        }

        public async Task AddReceiptAsync(Receipt receipt)
        {
            await _context.Receipts.AddAsync(receipt);
        }

        public async Task<Receipt?> GetReceiptAsync(
            int receiptId)
        {
            return await ReceiptQuery()
                .FirstOrDefaultAsync(r =>
                    r.ReceiptId == receiptId);
        }

        public async Task<Receipt?> GetReceiptByOrderAsync(
            int orderId)
        {
            return await ReceiptQuery()
                .FirstOrDefaultAsync(r =>
                    r.CafeOrderId == orderId);
        }

        private IQueryable<Receipt> ReceiptQuery()
        {
            return _context.Receipts
                .AsNoTracking()
                .Include(r => r.CafeOrder)
                    .ThenInclude(o => o.CafeTable)
                .Include(r => r.CafeOrder)
                    .ThenInclude(o => o.OrderItems)
                .Include(r => r.CafeOrder)
                    .ThenInclude(o => o.Payments);
        }
    }
}