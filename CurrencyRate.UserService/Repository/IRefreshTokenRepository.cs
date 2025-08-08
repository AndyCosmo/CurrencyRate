using CurrencyRate.Shared.DAL.Models;

namespace CurrencyRate.UserService.Repository
{
    public interface IRefreshTokenRepository
    {
        Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken ct = default);
        Task AddAsync(RefreshToken token, CancellationToken ct = default);
        public Task SaveChangesAsync(CancellationToken ct = default);
    }
}