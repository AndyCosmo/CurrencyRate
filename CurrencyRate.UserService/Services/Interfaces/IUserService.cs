using CurrencyRate.Shared.Requests;
using CurrencyRate.Shared.Responses;
using Microsoft.AspNetCore.Mvc;

namespace CurrencyRate.UserService.Services.Interfaces
{
    public interface IUserService
    {
        public Task<UserRegisterResponse> RegisterUser([FromBody] UserRegisterRequest userRegisterRequest, CancellationToken ct = default);
    }
}
