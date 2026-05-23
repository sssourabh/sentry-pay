using Microsoft.EntityFrameworkCore;
using SentryPay.PaymentService.Data;
using SentryPay.PaymentService.Entities;
using SentryPay.PaymentService.Repositories.Interfaces;

namespace SentryPay.PaymentService.Repositories.Implementation
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly PaymentDbContext _context;

        public PaymentRepository(PaymentDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Payment payment)
        {
            await _context.Payments.AddAsync(payment);
        }

        public async Task<Payment?> GetByIdAsync(Guid id)
        {
            return await _context.Payments
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<Payment>> GetAllAsync()
        {
            return await _context.Payments
                .OrderByDescending(x => x.CreatedAtUtc)
                .ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
