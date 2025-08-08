using CurrencyRate.Shared.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace CurrencyRate.Shared.DAL
{
    public class CurrencyRateDbContext(DbContextOptions<CurrencyRateDbContext> options) : DbContext(options)
    {
        public DbSet<Currency> Currencies { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserFavoriteCurrency> UserFavoriteCurrencies { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(60);
                entity.Property(e => e.Password).IsRequired().HasMaxLength(128);
            });

            /*
            modelBuilder.Entity<UserFavoriteCurrency>(entity =>
            {
                entity.HasKey(e => new { e.UserId, e.CurrencyId });
                entity.HasOne<Currency>()
                    .WithMany()
                    .HasForeignKey(e => e.CurrencyId);
            });

            modelBuilder.Entity<RefreshToken>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne<User>()
                    .WithMany()
                    .HasForeignKey(e => e.UserId);
            });
            */
        }
    }
}
