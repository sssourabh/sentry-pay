namespace SentryPay.Contracts.Events
{
    public class PaymentCompletedEvent
    {
        public Guid PaymentId { get; set; }

        public string UserId { get; set; } = String.Empty;

        public decimal Amount { get; set; }

        public string Currency { get; set; } = default!;

        public DateTime CreatedAtUtc { get; set; }
    }
}
