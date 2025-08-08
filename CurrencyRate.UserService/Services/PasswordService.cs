using CurrencyRate.Shared.Requests;
using CurrencyRate.UserService.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace CurrencyRate.UserService.Services
{
    public class PasswordService : IPasswordService
    {
        public PasswordService() { }

        public string GetCryptedPassword(string password)
        {
            var hasher = new PasswordHasher<object>();

            return hasher.HashPassword(null!, password);
        }

        public bool IsCorrect(string password, string cryptedPassword)
        {
            var hasher = new PasswordHasher<object>();

            if (hasher.VerifyHashedPassword(null!, cryptedPassword, password) == 0)
            {
                return false;
            }

            return true;
        }
    }
}
