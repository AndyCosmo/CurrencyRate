using CurrencyRate.Shared.DAL;
using CurrencyRate.Shared.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Xml.Linq;

namespace CurrencyRate.UserService.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly CurrencyRateDbContext _context;

        public UserRepository(CurrencyRateDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetUserByNameAsync(string name, CancellationToken ct = default)
        {
            return await _context.Users
                .Where(i => i.Name == name)
                .FirstOrDefaultAsync(ct);
        }

        public async Task AddAsync(User user, CancellationToken ct = default)
        {
            await _context.AddAsync(user, ct);
        }

        public async Task SaveChangesAsync(CancellationToken ct = default)
        {
            await _context.SaveChangesAsync(ct);
        }

        public async Task<User?> GetByIdAsync(long id, CancellationToken ct = default)
        {
            return await _context.Users
                .Where(i => i.Id == id)
                .FirstOrDefaultAsync(ct);
        }
    }
}
