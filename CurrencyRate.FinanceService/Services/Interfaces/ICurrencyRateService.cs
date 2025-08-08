using CurrencyRate.Shared.Responses;

namespace CurrencyRate.FinanceService.Services.Interfaces
{
    public interface ICurrencyRateService
    {
        Task<CurrenciesResponse> GetCurrencyRatesByUser(long userId, CancellationToken ct = default);
        Task<CurrenciesResponse> GetAllCurrencyRates(CancellationToken ct = default);
    }
}
