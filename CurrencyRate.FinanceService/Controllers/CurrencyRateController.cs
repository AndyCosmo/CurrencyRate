using CurrencyRate.FinanceService.Services.Interfaces;
using CurrencyRate.Shared.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace CurrencyRate.FinanceService.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/currencies")]
    public class CurrencyRateController : ControllerBase
    {
        private readonly ICurrencyRateService _currencyRateService;

        public CurrencyRateController(ICurrencyRateService currencyRateService)
        {
            _currencyRateService = currencyRateService;
        }

        [Authorize]
        [HttpGet("favorites")]
        public async Task<ActionResult<CurrenciesResponse>> GetUserFavoriteCurrencies(CancellationToken ct = default)
        {
            try
            {
                if (User?.Identity?.IsAuthenticated != true)
                {
                    throw new UnauthorizedAccessException("User is not authenticated");
                }

                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                   ?? User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

                if (string.IsNullOrEmpty(userIdClaim))
                {
                    throw new UnauthorizedAccessException("User ID claim not found");
                }

                if (!long.TryParse(userIdClaim, out var userId))
                {
                    throw new UnauthorizedAccessException($"Invalid user ID format: {userIdClaim}");
                }

                var currencies = await _currencyRateService.GetCurrencyRatesByUser(userId, ct);

                return Ok(currencies);
            }
            catch (OperationCanceledException)
            {
                return StatusCode(499, "Запрос отменен");
            }
        }

        [Authorize]
        [HttpGet("")]
        public async Task<ActionResult<CurrenciesResponse>> GetAll(CancellationToken ct = default)
        {
            try
            {
                var currencies = await _currencyRateService.GetAllCurrencyRates(ct);

                return Ok(currencies);
            }
            catch (OperationCanceledException)
            {
                return StatusCode(499, "Запрос отменен");
            }
        }
    }
}
