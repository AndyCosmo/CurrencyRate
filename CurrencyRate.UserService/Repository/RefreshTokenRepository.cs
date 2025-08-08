using CurrencyRate.Shared.DAL;
using CurrencyRate.Shared.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace CurrencyRate.UserService.Repository
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly CurrencyRateDbContext _context;

        public RefreshTokenRepository(CurrencyRateDbContext context)
        {
            _context = context;
        }

        public async Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken ct = default)
        {
            return await _context.RefreshTokens
                .Where(i => i.Token == token && !i.IsUsed)
                .FirstOrDefaultAsync(ct);
        }

        public async Task AddAsync(RefreshToken refreshToken, CancellationToken ct = default)
        {
            await _context.AddAsync(refreshToken, ct);
        }

        public async Task SaveChangesAsync(CancellationToken ct = default)
        {
            await _context.SaveChangesAsync(ct);
        }
    }
}
