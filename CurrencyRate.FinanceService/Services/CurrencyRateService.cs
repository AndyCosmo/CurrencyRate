using CurrencyRate.FinanceService.Repository;
using CurrencyRate.FinanceService.Services.Interfaces;
using CurrencyRate.Shared.DAL.Models;
using CurrencyRate.Shared.Responses;
using System.Security.Claims;

namespace CurrencyRate.FinanceService.Services
{
    public class CurrencyRateService : ICurrencyRateService
    {
        private readonly ICurrencyRepository _currencyRepository;

        public CurrencyRateService(ICurrencyRepository currencyRepository)
        {
            _currencyRepository = currencyRepository;
        }

        public async Task<CurrenciesResponse> GetCurrencyRatesByUser(long userId, CancellationToken ct = default)
        {
            var favoriteCurrencies = await _currencyRepository.GetFavoritesByUserIdAsync(userId, ct);

            return MapToResponse(favoriteCurrencies);
        }

        public async Task<CurrenciesResponse> GetAllCurrencyRates(CancellationToken ct = default)
        {
            var currencies = await _currencyRepository.GetList(ct);

            return MapToResponse(currencies);
        }

        private CurrenciesResponse MapToResponse(List<UserFavoriteCurrency> currencies)
        {
            return new CurrenciesResponse
            {
                Currencies = currencies.Select(i => new CurrencyResponse
                {
                    Name = i.Currency?.Name ?? string.Empty,
                    Rate = i.Currency?.Rate ?? 0,
                }).ToList(),
            };
        }

        private CurrenciesResponse MapToResponse(List<Currency> currencies)
        {
            return new CurrenciesResponse
            {
                Currencies = currencies.Select(i => new CurrencyResponse
                {
                    Name = i.Name,
                    Rate = i.Rate,
                }).ToList(),
            };
        }
    }
}
