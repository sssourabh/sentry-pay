namespace SentryPay.WalletService.DTOs
{
    public class CreditWalletRequest
    {
        public string UserId { get; set; } = string.Empty;

        public decimal Amount { get; set; }
    }
}
