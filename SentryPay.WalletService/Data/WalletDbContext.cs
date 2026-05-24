using Microsoft.EntityFrameworkCore;
using SentryPay.WalletService.Entities;
using System.Reflection.Emit;

namespace SentryPay.WalletService.Data
{
    public class WalletDbContext : DbContext
    {
        public WalletDbContext(
            DbContextOptions<WalletDbContext> options)
            : base(options)
        {
        }

        public DbSet<Wallet> Wallets => Set<Wallet>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Wallet>()
                .HasIndex(x => x.UserId)
                .IsUnique();

            modelBuilder.Entity<Wallet>()
                .Property(x => x.Balance)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Wallet>()
                .Property(x => x.Version)
                .IsConcurrencyToken()
                .ValueGeneratedOnAddOrUpdate();
        }
    }
}
