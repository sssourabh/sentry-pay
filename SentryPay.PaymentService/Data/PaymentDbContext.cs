using Microsoft.EntityFrameworkCore;
using SentryPay.PaymentService.Entities;

namespace SentryPay.PaymentService.Data
{
    public class PaymentDbContext : DbContext
    {
        public PaymentDbContext(DbContextOptions<PaymentDbContext> options)
            : base(options)
        {
        }

        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<PaymentIdempotency> PaymentIdempotencies => Set<PaymentIdempotency>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PaymentIdempotency>().HasIndex(x => x.IdempotencyKey).IsUnique();
        }
    }
}
