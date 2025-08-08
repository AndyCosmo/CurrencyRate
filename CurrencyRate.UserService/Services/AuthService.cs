using CurrencyRate.Shared.DAL;
using CurrencyRate.Shared.DAL.Models;
using CurrencyRate.Shared.Requests;
using CurrencyRate.Shared.Responses;
using CurrencyRate.UserService.Repository;
using CurrencyRate.UserService.Services.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace CurrencyRate.UserService.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordService _passwordService;
        private readonly IConfiguration _config;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly CurrencyRateDbContext _context;

        public AuthService(IUserRepository userRepository,
            IPasswordService passwordService,
            IConfiguration config,
            IRefreshTokenRepository refreshTokenRepository,
            CurrencyRateDbContext context)
        {
            _userRepository = userRepository;
            _passwordService = passwordService;
            _config = config;
            _refreshTokenRepository = refreshTokenRepository;
            _context = context;
        }

        public async Task<UserLoginResponse> Login(UserLoginRequest request, CancellationToken ct = default)
        {
            var user = await _userRepository.GetUserByNameAsync(request.Name, ct);

            if (user is null || !_passwordService.IsCorrect(request.Password, user.Password))
            {
                throw new UnauthorizedAccessException("Введено неверное имя пользователя или пароль");
            }

            var tokens = GenerateTokens(user);

            // Сохранение refresh-токена
            await _refreshTokenRepository.AddAsync(new RefreshToken
            {
                Token = tokens.RefreshToken,
                UserId = user.Id,
                ExpiresAt = DateTime.UtcNow.AddDays(7)
            }, ct);

            await _refreshTokenRepository.SaveChangesAsync(ct);

            return tokens;
        }

        public async Task Logout(string refreshToken, CancellationToken ct = default)
        {
            var token = await _refreshTokenRepository.GetByTokenAsync(refreshToken, ct);

            if (token != null)
            {
                token.IsUsed = true;

                await _refreshTokenRepository.SaveChangesAsync(ct);
            }
        }

        public async Task<UserLoginResponse> RefreshToken(string refreshToken, CancellationToken ct = default)
        {
            UserLoginResponse? newTokens;

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var storedToken = await _refreshTokenRepository.GetByTokenAsync(refreshToken, ct);

                if (storedToken == null || storedToken.ExpiresAt < DateTime.UtcNow || storedToken.IsUsed)
                {
                    throw new SecurityTokenException("Неверный рефреш токен");
                }

                storedToken.IsUsed = true;

                var user = await _userRepository.GetByIdAsync(storedToken.UserId, ct) ?? throw new KeyNotFoundException("Пользователь не найден");
                newTokens = GenerateTokens(user);

                // Сохранение нового refresh-токена
                await _refreshTokenRepository.AddAsync(new RefreshToken
                {
                    Token = newTokens.RefreshToken,
                    UserId = user.Id,
                    ExpiresAt = DateTime.UtcNow.AddDays(7)
                }, ct);

                await _context.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);
            }
            catch
            {
                await transaction.RollbackAsync(ct);
                throw;
            }

            return newTokens;
        }

        /// <summary>
        /// Сгенерировать пару токенов JWT+RT
        /// </summary>
        private UserLoginResponse GenerateTokens(User user)
        {
            var accessToken = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                claims:
                [
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.Name)
                ],
                expires: DateTime.UtcNow.AddMinutes(15),
                signingCredentials: new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Secret"] ?? string.Empty)),
                    SecurityAlgorithms.HmacSha256)
            );

            return new UserLoginResponse
            {
                AccessToken = new JwtSecurityTokenHandler().WriteToken(accessToken),
                RefreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)),
                ExpiresInSec = 900
            };
        }
    }
}
