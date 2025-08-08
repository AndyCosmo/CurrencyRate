using CurrencyRate.BackgroundDataCollector.Interfaces;
using CurrencyRate.Shared.DAL;
using CurrencyRate.Shared.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Xml;

namespace CurrencyRate.BackgroundDataCollector.Services
{
    internal class CurrencyRateService : ICurrencyRateService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<CurrencyRateService> _logger;
        private readonly IServiceProvider _serviceProvider;

        public CurrencyRateService(
            IHttpClientFactory httpClientFactory,
            IServiceProvider serviceProvider,
            ILogger<CurrencyRateService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        public async Task UpdateCurrencyRatesAsync()
        {
            var client = _httpClientFactory.CreateClient();
            HttpResponseMessage response;

            try
            {
                response = await client.GetAsync("http://www.cbr.ru/scripts/XML_daily.asp");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка получения данных о курсе валют: {ex.Message}");
                return;
            }

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError($"Ошибка получения данных о курсе валют. Код ошибки: {response.StatusCode}");
                return;
            }

            var content = await response.Content.ReadAsStringAsync();
            var currencyRates = ParseXmlCurrencyRates(content);

            await UpdateCurrencyRates(currencyRates);
        }

        private List<Currency> ParseXmlCurrencyRates(string content)
        {
            var result = new List<Currency>();
            var xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(content);

            var currencyRatesNodes = xmlDoc.SelectNodes("ValCurs/Valute");
            if (currencyRatesNodes is null)
            {
                return result;
            }

            foreach (XmlNode currencyRateNode in currencyRatesNodes)
            {
                string name = string.Empty;
                try
                {
                    name = currencyRateNode.SelectSingleNode("Name")?.InnerText ?? string.Empty;
                    var rate = decimal.Parse(currencyRateNode.SelectSingleNode("Value")?.InnerText
                                ?? throw new InvalidCastException($"Ошибка получения значения курса валюты к рублю для {name}"));

                    result.Add(new Currency
                    {
                        Name = name,
                        Rate = rate,
                    });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Ошибка получения значения курса валюты к рублю для {name}: {ex.Message}");
                }
            }

            return result;
        }

        private async Task UpdateCurrencyRates(List<Currency> newCurrencies)
        {
            using var scope = _serviceProvider.CreateScope();
            using var dbContext = scope.ServiceProvider
                    .GetRequiredService<CurrencyRateDbContext>();
            {
                var currentCurrencies = await dbContext.Currencies.ToListAsync();

                // Удаляем из БД те валюты, которые перестали приходить из источника
                var currenciesToDelete = currentCurrencies.Where(i => !newCurrencies.Any(j => j.Name == i.Name));
                foreach (var currency in currenciesToDelete)
                {
                    dbContext.Currencies.Remove(currency);
                }

                foreach (var newCurrency in newCurrencies)
                {
                    var existing = currentCurrencies.Find(c => c.Name == newCurrency.Name);

                    if (existing != null)
                    {
                        existing.Rate = newCurrency.Rate;

                        dbContext.Currencies.Update(existing);
                    }
                    else
                    {
                        await dbContext.Currencies.AddAsync(newCurrency);
                    }
                }

                await dbContext.SaveChangesAsync();
            }
        }
    }
}
