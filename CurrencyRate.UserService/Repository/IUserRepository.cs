using CurrencyRate.Shared.DAL.Models;

namespace CurrencyRate.UserService.Repository
{
    public interface IUserRepository
    {
        public Task<User?> GetUserByNameAsync(string name, CancellationToken ct = default);
        public Task AddAsync(User user, CancellationToken ct = default);
        public Task SaveChangesAsync(CancellationToken ct = default);
        public Task<User?> GetByIdAsync(long id,  CancellationToken ct = default);
    }
}