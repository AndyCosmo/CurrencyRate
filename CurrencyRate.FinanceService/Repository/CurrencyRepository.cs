using CurrencyRate.Shared.DAL;
using CurrencyRate.Shared.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace CurrencyRate.FinanceService.Repository
{
    public class CurrencyRepository : ICurrencyRepository
    {
        private readonly CurrencyRateDbContext _context;

        public CurrencyRepository(CurrencyRateDbContext context)
        {
            _context = context;
        }

        public async Task<List<UserFavoriteCurrency>> GetFavoritesByUserIdAsync(long userId, CancellationToken ct = default)
        {
            return await _context.UserFavoriteCurrencies
                .AsNoTracking()
                .Where(i => i.UserId == userId)
                .Include(i => i.Currency)
                .ToListAsync(ct);
        }

        public async Task<List<Currency>> GetList(CancellationToken ct = default)
        {
            return await _context.Currencies
               .AsNoTracking()
               .ToListAsync(ct);
        }
    }
}
