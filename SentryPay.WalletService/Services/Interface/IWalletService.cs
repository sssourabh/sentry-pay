using SentryPay.WalletService.DTOs;
using SentryPay.WalletService.Entities;

namespace SentryPay.WalletService.Services.Interface
{
    public interface IWalletService
    {
        Task<Wallet> CreateWalletAsync(CreateWalletRequest request);

        Task<Wallet?> GetWalletAsync(string userId);

        Task DebitAsync(DebitWalletRequest request);

        Task CreditAsync(CreditWalletRequest request);
    }
}
