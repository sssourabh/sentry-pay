using FluentValidation;
using SentryPay.PaymentService.DTOs;
using SentryPay.PaymentService.Entities;
using SentryPay.PaymentService.Enums;
using SentryPay.PaymentService.Repositories.Interfaces;
using SentryPay.PaymentService.Services.Interfaces;

namespace SentryPay.PaymentService.Services.Implementation
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IValidator<CreatePaymentRequest> _validator;

        public PaymentService(
            IPaymentRepository paymentRepository,
            IValidator<CreatePaymentRequest> validator)
        {
            _paymentRepository = paymentRepository;
            _validator = validator;
        }

        public async Task<Payment> CreatePaymentAsync(
            CreatePaymentRequest request)
        {
            var validationResult = await _validator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                throw new ValidationException(
                    validationResult.Errors);
            }

            var payment = new Payment
            {
                Id = Guid.NewGuid(),
                UserId = request.UserId,
                Amount = request.Amount,
                Currency = request.Currency,
                Status = PaymentStatus.Pending
            };

            await _paymentRepository.AddAsync(payment);

            await _paymentRepository.SaveChangesAsync();

            return payment;
        }

        public async Task<Payment?> GetPaymentByIdAsync(Guid id)
        {
            return await _paymentRepository.GetByIdAsync(id);
        }

        public async Task<List<Payment>> GetAllPaymentsAsync()
        {
            return await _paymentRepository.GetAllAsync();
        }

        public async Task ProcessPaymentAsync(Guid paymentId)
        {
            var payment = await _paymentRepository.GetByIdAsync(paymentId);

            if (payment is null)
            {
                throw new Exception("Payment not found");
            }

            if (payment.Status != PaymentStatus.Pending)
            {
                throw new Exception("Only pending payments can be processed");
            }

            payment.Status = PaymentStatus.Processing;

            await _paymentRepository.SaveChangesAsync();

            // Simulate payment gateway processing
            await Task.Delay(2000);

            payment.Status = PaymentStatus.Completed;

            await _paymentRepository.SaveChangesAsync();
        }
    }
}
