using Microsoft.AspNetCore.Identity.Data;

namespace CurrencyRate.UserService.Services.Interfaces
{
    public interface IPasswordService
    {
        public string GetCryptedPassword(string password);
        public bool IsCorrect(string password, string cryptedPassword);
    }
}
