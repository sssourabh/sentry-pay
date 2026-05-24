using SentryPay.WalletService.Entities;

namespace SentryPay.WalletService.Repositories.Interface
{
    public interface IWalletRepository
    {
        Task AddAsync(Wallet wallet);

        Task<Wallet?> GetByUserIdAsync(string userId);

        Task SaveChangesAsync();
    }
}
