using Microsoft.EntityFrameworkCore;
using SentryPay.WalletService.Data;
using SentryPay.WalletService.Entities;
using SentryPay.WalletService.Repositories.Interface;

namespace SentryPay.WalletService.Repositories.Implementation
{
    public class WalletRepository : IWalletRepository
    {
        private readonly WalletDbContext _context;

        public WalletRepository(WalletDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Wallet wallet)
        {
            await _context.Wallets.AddAsync(wallet);
        }

        public async Task<Wallet?> GetByUserIdAsync(string userId)
        {
            return await _context.Wallets.FirstOrDefaultAsync(x => x.UserId == userId);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
