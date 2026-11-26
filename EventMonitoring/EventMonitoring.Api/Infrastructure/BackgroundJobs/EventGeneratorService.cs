using EventMonitoring.Api.Application.DTOs;
using EventMonitoring.Api.Application.Interfaces;
using EventMonitoring.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EventMonitoring.Api.Infrastructure.BackgroundJobs;

public class EventGeneratorService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<EventGeneratorService> _logger;

    public EventGeneratorService(
        IServiceScopeFactory scopeFactory,
        ILogger<EventGeneratorService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();

                var context = scope.ServiceProvider
                    .GetRequiredService<EventMonitoringDbContext>();

                var eventService = scope.ServiceProvider
                    .GetRequiredService<IEventService>();

                var metricService = scope.ServiceProvider
                    .GetRequiredService<IMetricService>();

                var alertService = scope.ServiceProvider
                    .GetRequiredService<IAlertService>();

                var sources = await context.EventSources
                    .Where(source => source.IsActive)
                    .ToListAsync(stoppingToken);

                foreach (var source in sources)
                {
                    var random = Random.Shared;

                    if (source.SourceType == "IoT")
                    {
                        var temperature = 18 + random.NextDouble() * 25;

                        await metricService.CreateAsync(
                            new CreateMetricRequest(
                                source.Id,
                                "temperature",
                                Math.Round(temperature, 2),
                                "°C"
                            )
                        );
                    }
                    else
                    {
                        var cpuUsage = 10 + random.NextDouble() * 90;

                        await metricService.CreateAsync(
                            new CreateMetricRequest(
                                source.Id,
                                "cpu_usage",
                                Math.Round(cpuUsage, 2),
                                "%"
                            )
                        );
                    }

                    var severity = random.Next(1, 5);

                    await eventService.CreateAsync(
                        new CreateEventRequest(
                            source.Id,
                            severity >= 3 ? 3 : 1,
                            severity,
                            $"Автоматично згенерована подія для {source.Name}",
                            $"{{\"value\":{Math.Round(random.NextDouble() * 100, 2)}}}"
                        )
                    );
                }

                await alertService.EvaluateRulesAsync();
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Помилка під час генерації подій"
                );
            }

            await Task.Delay(
                TimeSpan.FromSeconds(10),
                stoppingToken
            );
        }
    }
}