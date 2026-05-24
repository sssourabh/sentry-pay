namespace SentryPay.WalletService.DTOs
{
    public class CreateWalletRequest
    {
        public string UserId { get; set; } = string.Empty;

        public decimal InitialBalance { get; set; }
    }
}
