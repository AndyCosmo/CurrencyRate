using CurrencyRate.Shared.DAL;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDbContext<CurrencyRateDbContext>(
    x => x.UseNpgsql(builder.Configuration.GetConnectionString("Default"),
    options =>
    {
        options.MigrationsAssembly("CurrencyRate.MigrationService");
        options.EnableRetryOnFailure(5, TimeSpan.FromSeconds(15), null);
    }));

var host = builder.Build();
try
{
    using var dbContext = host.Services.GetService<CurrencyRateDbContext>() ?? throw new Exception("Ошибка получения контекста БД");
    await dbContext.Database.MigrateAsync();

    Console.WriteLine("Миграции успешно применены");
}
catch (Exception ex)
{
    Console.WriteLine($"Ошибка при применении миграций: {ex.Message}");
}

return 0;