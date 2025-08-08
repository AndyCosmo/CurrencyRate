using CurrencyRate.Shared.DAL.Models;

namespace CurrencyRate.FinanceService.Repository
{
    public interface ICurrencyRepository
    {
        Task<List<UserFavoriteCurrency>> GetFavoritesByUserIdAsync(long userId, CancellationToken ct = default);
        Task<List<Currency>> GetList(CancellationToken ct = default);
    }
}
