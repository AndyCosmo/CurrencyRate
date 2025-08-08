using CurrencyRate.Shared.DAL.Models;
using CurrencyRate.Shared.Requests;
using CurrencyRate.Shared.Responses;
using CurrencyRate.UserService.Repository;
using CurrencyRate.UserService.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CurrencyRate.UserService.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordService _passwordService;

        public UserService(IUserRepository userRepository, IPasswordService passwordService)
        {
            _userRepository = userRepository;
            _passwordService = passwordService;
        }

        public async Task<UserRegisterResponse> RegisterUser([FromBody] UserRegisterRequest userRegisterRequest, CancellationToken ct = default)
        {
            var user = await _userRepository.GetUserByNameAsync(userRegisterRequest.Name, ct);

            if (user is not null)
            {
                throw new ArgumentException("Имя уже занято другим пользователем.");
            }

            var hasher = new PasswordHasher<object>();

            user = new User
            {
                Name = userRegisterRequest.Name,
                Password = _passwordService.GetCryptedPassword(userRegisterRequest.Password)
            };

            await _userRepository.AddAsync(user, ct);
            await _userRepository.SaveChangesAsync(ct);

            return new UserRegisterResponse
            {
                Id = user.Id,
                Name = user.Name,
            };
        }
    }
}
