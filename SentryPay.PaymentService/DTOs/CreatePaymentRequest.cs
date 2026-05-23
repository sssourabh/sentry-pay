namespace SentryPay.PaymentService.DTOs
{
    public class CreatePaymentRequest
    {
        public string UserId { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public string Currency { get; set; } = "USD";
    }
}
