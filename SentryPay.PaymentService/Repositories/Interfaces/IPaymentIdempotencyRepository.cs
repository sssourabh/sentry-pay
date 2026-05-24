using SentryPay.PaymentService.Entities;

namespace SentryPay.PaymentService.Repositories.Interfaces
{
    public interface IPaymentIdempotencyRepository
    {
        Task<PaymentIdempotency?> GetByKeyAsync(string idempotencyKey);

        Task AddAsync(PaymentIdempotency paymentIdempotency);

        Task UpdateAsync(PaymentIdempotency paymentIdempotency);

        Task SaveChangesAsync();
    }
}
