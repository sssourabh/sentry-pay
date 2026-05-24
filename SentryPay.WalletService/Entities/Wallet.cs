using System.ComponentModel.DataAnnotations;

namespace SentryPay.WalletService.Entities
{
    public class Wallet
    {
        public Guid Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        public decimal Balance { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        [ConcurrencyCheck]
        public uint Version { get; set; }
    }
}
