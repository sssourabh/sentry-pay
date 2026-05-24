using Microsoft.EntityFrameworkCore;
using SentryPay.PaymentService.Data;
using SentryPay.PaymentService.Entities;
using SentryPay.PaymentService.Repositories.Interfaces;

namespace SentryPay.PaymentService.Repositories.Implementation
{
    public class PaymentIdempotencyRepository : IPaymentIdempotencyRepository
    {
        private readonly PaymentDbContext _context;

        public PaymentIdempotencyRepository(PaymentDbContext context)
        {
            _context = context;
        }

        public async Task<PaymentIdempotency?> GetByKeyAsync(string idempotencyKey)
        {
            return await _context.PaymentIdempotencies
                .FirstOrDefaultAsync(x => x.IdempotencyKey == idempotencyKey);
        }

        public async Task AddAsync(PaymentIdempotency paymentIdempotency)
        {
            await _context.PaymentIdempotencies.AddAsync(paymentIdempotency);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
