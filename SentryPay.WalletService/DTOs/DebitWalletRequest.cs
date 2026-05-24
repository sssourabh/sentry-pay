namespace SentryPay.WalletService.DTOs
{
    public class DebitWalletRequest
    {
        public string UserId { get; set; } = string.Empty;

        public decimal Amount { get; set; } 
    }
}
