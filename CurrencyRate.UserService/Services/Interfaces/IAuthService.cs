using CurrencyRate.Shared.Requests;
using CurrencyRate.Shared.Responses;
using Microsoft.AspNetCore.Identity.Data;

namespace CurrencyRate.UserService.Services.Interfaces
{
    public interface IAuthService
    {
        public Task<UserLoginResponse> Login(UserLoginRequest request, CancellationToken ct = default);
        public Task<UserLoginResponse> RefreshToken(string refreshToken, CancellationToken ct = default);
        public Task Logout(string tokenToRefresh, CancellationToken ct = default);
    }
}
