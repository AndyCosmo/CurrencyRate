using CurrencyRate.BackgroundDataCollector.Interfaces;

namespace CurrencyRate.BackgroundDataCollector
{
    public class Worker : BackgroundService
    {
        private readonly ICurrencyRateService _currencyRateService;
        private readonly ILogger<Worker> _logger;
        private readonly TimeSpan _updateIterationInterval = TimeSpan.FromHours(1);

        public Worker(ICurrencyRateService currencyRateService,
            ILogger<Worker> logger)
        {
            _currencyRateService = currencyRateService;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Сервис фонового сбора данных курса валют запущен");

            while (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("Начат сбор и обновление данных курса валют");
                await _currencyRateService.UpdateCurrencyRatesAsync();
                _logger.LogInformation($"Закончен сбор и обновление данных курса валют. Следующая итерация в {(DateTime.Now + _updateIterationInterval)}");

                await Task.Delay(_updateIterationInterval, stoppingToken);
            }
        }
    }
}
