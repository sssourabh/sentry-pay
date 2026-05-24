using Microsoft.EntityFrameworkCore;
using SentryPay.WalletService.Data;
using SentryPay.WalletService.DTOs;
using SentryPay.WalletService.Entities;
using SentryPay.WalletService.Repositories.Interface;
using SentryPay.WalletService.Services.Interface;

namespace SentryPay.WalletService.Services.Implementation
{
    public class WalletService : IWalletService
    {
        private readonly IWalletRepository _walletRepository;
        private readonly WalletDbContext _context;

        public WalletService(
            IWalletRepository walletRepository,
            WalletDbContext context)
        {
            _walletRepository = walletRepository;
            _context = context;
        }

        public async Task<Wallet> CreateWalletAsync(
            CreateWalletRequest request)
        {
            var existingWallet = await _walletRepository.GetByUserIdAsync(request.UserId);

            if (existingWallet is not null)
            {
                throw new Exception("Wallet already exists");
            }

            var wallet = new Wallet
            {
                Id = Guid.NewGuid(),
                UserId = request.UserId,
                Balance = request.InitialBalance
            };

            await _walletRepository.AddAsync(wallet);

            await _walletRepository.SaveChangesAsync();

            return wallet;
        }

        public async Task<Wallet?> GetWalletAsync(string userId)
        {
            return await _walletRepository.GetByUserIdAsync(userId);
        }

        public async Task DebitAsync(DebitWalletRequest request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var wallet = await _walletRepository.GetByUserIdAsync(request.UserId);

                if (wallet is null)
                {
                    throw new Exception("Wallet not found");
                }

                if (wallet.Balance < request.Amount)
                {
                    throw new Exception("Insufficient balance");
                }

                wallet.Balance -= request.Amount;

                await _walletRepository.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                await transaction.RollbackAsync();

                throw new Exception("Concurrency conflict occurred");
            }
            catch
            {
                await transaction.RollbackAsync();

                throw;
            }
        }

        public async Task CreditAsync(CreditWalletRequest request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var wallet = await _walletRepository.GetByUserIdAsync(request.UserId);

                if (wallet is null)
                {
                    throw new Exception("Wallet not found");
                }

                wallet.Balance += request.Amount;

                await _walletRepository.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();

                throw;
            }
        }
    }
}
