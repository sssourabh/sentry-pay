namespace SentryPay.PaymentService.Entities
{
    public class PaymentIdempotency
    {
        public Guid Id { get; set; }

        public string IdempotencyKey { get; set; } = string.Empty;

        public Guid PaymentId { get; set; }

        public string Response { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}
