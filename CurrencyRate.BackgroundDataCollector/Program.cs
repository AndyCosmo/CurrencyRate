using CurrencyRate.BackgroundDataCollector;
using CurrencyRate.BackgroundDataCollector.Interfaces;
using CurrencyRate.BackgroundDataCollector.Services;
using CurrencyRate.Shared.DAL;
using Microsoft.EntityFrameworkCore;
using System.Text;

Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();
builder.Services.AddSingleton<ICurrencyRateService, CurrencyRateService>();
builder.Services.AddHttpClient();

builder.Services.AddDbContext<CurrencyRateDbContext>(x => x.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddLogging(loggingBuilder =>
{
    loggingBuilder.AddConsole();
});

var host = builder.Build();
host.Run();
