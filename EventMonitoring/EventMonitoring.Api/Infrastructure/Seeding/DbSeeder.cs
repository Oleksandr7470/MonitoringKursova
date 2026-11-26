using System.Text.Json;
using EventMonitoring.Api.Domain.Entities;
using EventMonitoring.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EventMonitoring.Api.Infrastructure.Seeding;

public class DbSeeder
{
    private readonly EventMonitoringDbContext _context;
    private readonly ILogger<DbSeeder> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public DbSeeder(
        EventMonitoringDbContext context,
        ILogger<DbSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task SeedAsync(
        CancellationToken cancellationToken = default)
    {
        await SeedEventTypesAsync(cancellationToken);
        await SeedEventSourcesAsync(cancellationToken);
        await SeedUsersAsync(cancellationToken);
        await SeedAlertRulesAsync(cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedEventTypesAsync(
        CancellationToken cancellationToken)
    {
        var filePath = GetSeedFilePath("event-types.json");

        if (!File.Exists(filePath))
        {
            _logger.LogWarning("Файл {FilePath} не знайдено.", filePath);
            return;
        }

        await using var stream = File.OpenRead(filePath);

        var items = await JsonSerializer
            .DeserializeAsync<List<EventTypeSeedModel>>(
                stream,
                JsonOptions,
                cancellationToken) ?? [];

        foreach (var item in items)
        {
            var exists = await _context.EventTypes
                .AnyAsync(
                    type => type.Name == item.Name,
                    cancellationToken);

            if (exists)
            {
                continue;
            }

            _context.EventTypes.Add(new EventType
            {
                Name = item.Name,
                Description = item.Description
            });
        }
    }

    private async Task SeedEventSourcesAsync(
        CancellationToken cancellationToken)
    {
        var filePath = GetSeedFilePath("event-sources.json");

        if (!File.Exists(filePath))
        {
            _logger.LogWarning("Файл {FilePath} не знайдено.", filePath);
            return;
        }

        await using var stream = File.OpenRead(filePath);

        var items = await JsonSerializer
            .DeserializeAsync<List<EventSourceSeedModel>>(
                stream,
                JsonOptions,
                cancellationToken) ?? [];

        foreach (var item in items)
        {
            var exists = await _context.EventSources
                .AnyAsync(
                    source => source.Name == item.Name,
                    cancellationToken);

            if (exists)
            {
                continue;
            }

            _context.EventSources.Add(new EventSource
            {
                Name = item.Name,
                Description = item.Description,
                SourceType = item.SourceType,
                IsActive = item.IsActive
            });
        }
    }

    private async Task SeedUsersAsync(
        CancellationToken cancellationToken)
    {
        var filePath = GetSeedFilePath("users.json");

        if (!File.Exists(filePath))
        {
            _logger.LogWarning("Файл {FilePath} не знайдено.", filePath);
            return;
        }

        await using var stream = File.OpenRead(filePath);

        var items = await JsonSerializer
            .DeserializeAsync<List<UserSeedModel>>(
                stream,
                JsonOptions,
                cancellationToken) ?? [];

        foreach (var item in items)
        {
            var exists = await _context.Users
                .AnyAsync(
                    user => user.Email == item.Email,
                    cancellationToken);

            if (exists)
            {
                continue;
            }

            _context.Users.Add(new User
            {
                Email = item.Email,
                FullName = item.FullName,
                Role = item.Role,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(item.Password)
            });
        }
    }

    private async Task SeedAlertRulesAsync(
        CancellationToken cancellationToken)
    {
        var filePath = GetSeedFilePath("alert-rules.json");

        if (!File.Exists(filePath))
        {
            _logger.LogWarning("Файл {FilePath} не знайдено.", filePath);
            return;
        }

        await using var stream = File.OpenRead(filePath);

        var items = await JsonSerializer
            .DeserializeAsync<List<AlertRuleSeedModel>>(
                stream,
                JsonOptions,
                cancellationToken) ?? [];

        foreach (var item in items)
        {
            var exists = await _context.AlertRules
                .AnyAsync(
                    rule => rule.Name == item.Name,
                    cancellationToken);

            if (exists)
            {
                continue;
            }

            var source = await _context.EventSources
                .FirstOrDefaultAsync(
                    entity => entity.Name == item.SourceName,
                    cancellationToken);

            _context.AlertRules.Add(new AlertRule
            {
                Name = item.Name,
                SourceId = source?.Id,
                MetricName = item.MetricName,
                Operator = item.Operator,
                Threshold = item.Threshold,
                TimeWindowMinutes = item.TimeWindowMinutes,
                Severity = item.Severity,
                IsActive = item.IsActive
            });
        }
    }

    private string GetSeedFilePath(string fileName)
    {
        return Path.Combine(
            AppContext.BaseDirectory,
            "Data",
            "Seed",
            fileName
        );
    }

    private sealed record EventTypeSeedModel(
        string Name,
        string? Description);

    private sealed record EventSourceSeedModel(
        string Name,
        string? Description,
        string SourceType,
        bool IsActive);

    private sealed record UserSeedModel(
        string Email,
        string Password,
        string FullName,
        string Role);

    private sealed record AlertRuleSeedModel(
        string Name,
        string SourceName,
        string MetricName,
        string Operator,
        double Threshold,
        int TimeWindowMinutes,
        int Severity,
        bool IsActive);
}