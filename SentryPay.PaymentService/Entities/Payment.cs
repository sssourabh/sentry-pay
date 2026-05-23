using SentryPay.PaymentService.Enums;

namespace SentryPay.PaymentService.Entities
{
    public class Payment
    {
        public Guid Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public string Currency { get; set; } = "USD";

        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}
