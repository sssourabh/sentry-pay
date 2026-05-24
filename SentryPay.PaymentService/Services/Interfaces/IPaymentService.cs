using SentryPay.PaymentService.DTOs;
using SentryPay.PaymentService.Entities;

namespace SentryPay.PaymentService.Services.Interfaces
{
    public interface IPaymentService
    {
        Task<Payment> CreatePaymentAsync(CreatePaymentRequest request);

        Task<Payment?> GetPaymentByIdAsync(Guid id);

        Task<List<Payment>> GetAllPaymentsAsync();

        Task<string> ProcessPaymentAsync(Guid paymentId, string idempotencyKey);
    }
}
