using FluentValidation;
using SentryPay.Contracts.Events;
using SentryPay.PaymentService.Clients.Interface;
using SentryPay.PaymentService.DTOs;
using SentryPay.PaymentService.Entities;
using SentryPay.PaymentService.Enums;
using SentryPay.PaymentService.Infrastructure.Messaging.Interface;
using SentryPay.PaymentService.Repositories.Interfaces;
using SentryPay.PaymentService.Services.Interfaces;

namespace SentryPay.PaymentService.Services.Implementation
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IValidator<CreatePaymentRequest> _validator;
        private readonly IWalletServiceClient _walletServiceClient;
        private readonly IPaymentIdempotencyRepository _paymentIdempotencyRepository;
        private readonly IKafkaProducer _kafkaProducer;

        public PaymentService(
            IPaymentRepository paymentRepository,
            IValidator<CreatePaymentRequest> validator,
            IWalletServiceClient walletServiceClient,
            IPaymentIdempotencyRepository paymentIdempotencyRepository,
            IKafkaProducer kafkaProducer)
        {
            _paymentRepository = paymentRepository;
            _validator = validator;
            _walletServiceClient = walletServiceClient;
            _paymentIdempotencyRepository = paymentIdempotencyRepository;
            _kafkaProducer = kafkaProducer;
        }

        public async Task<Payment> CreatePaymentAsync(CreatePaymentRequest request)
        {
            var validationResult = await _validator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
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

        public async Task<string> ProcessPaymentAsync(Guid paymentId, string idempotencyKey)
        {
            var payment = await _paymentRepository.GetByIdAsync(paymentId);

            if (payment is null)
            {
                throw new Exception("Payment not found");
            }

            var idempotencyRecord = new PaymentIdempotency
                {
                    Id = Guid.NewGuid(),
                    IdempotencyKey = idempotencyKey,
                    PaymentId = payment.Id,
                    Status = "Processing"
                };

            try
            {
                await _paymentIdempotencyRepository.AddAsync(idempotencyRecord);

                await _paymentIdempotencyRepository.SaveChangesAsync();
            }
            catch
            {
                var existingRequest = await _paymentIdempotencyRepository.GetByKeyAsync(idempotencyKey);

                if (existingRequest is not null)
                {
                    if (existingRequest.Status == "Completed")
                    {
                        return existingRequest.Response;
                    }

                    if (existingRequest.Status == "Processing")
                    {
                        throw new Exception("Request is already processing");
                    }
                }

                throw;
            }

            if (payment.Status != PaymentStatus.Pending)
            {
                throw new Exception("Only pending payments can be processed");
            }

            payment.Status = PaymentStatus.Processing;

            await _paymentRepository.SaveChangesAsync();

            var debitSucceeded = await _walletServiceClient.DebitAsync(payment.UserId, payment.Amount);

            if (!debitSucceeded)
            {
                payment.Status = PaymentStatus.Failed;

                idempotencyRecord.Status = "Failed";

                idempotencyRecord.Response = "Wallet debit failed";

                await _paymentRepository.SaveChangesAsync();

                await _paymentIdempotencyRepository.UpdateAsync(idempotencyRecord);

                await _paymentIdempotencyRepository.SaveChangesAsync();

                throw new Exception("Wallet debit failed");
            }

            payment.Status = PaymentStatus.Completed;

            await _paymentRepository.SaveChangesAsync();

            await _kafkaProducer.ProduceAsync("payment-completed", new PaymentCompletedEvent
                {
                    PaymentId = payment.Id,
                    UserId = payment.UserId,
                    Amount = payment.Amount,
                    Currency = payment.Currency,
                    CreatedAtUtc = payment.CreatedAtUtc
                });

            idempotencyRecord.Status = "Completed";

            idempotencyRecord.Response = "Payment processed successfully";

            await _paymentIdempotencyRepository.UpdateAsync(idempotencyRecord);

            await _paymentIdempotencyRepository.SaveChangesAsync();

            return "Payment processed successfully";
        }
    }
}
