using SentryPay.PaymentService.Entities;

namespace SentryPay.PaymentService.Repositories.Interfaces
{
    public interface IPaymentRepository
    {
        Task AddAsync(Payment payment);

        Task<Payment?> GetByIdAsync(Guid id);

        Task<List<Payment>> GetAllAsync();

        Task SaveChangesAsync();
    }
}
