using EventMonitoring.Api.Application.DTOs;
using EventMonitoring.Api.Application.Interfaces;
using EventMonitoring.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EventMonitoring.Api.Application.Services;

public class AlertService : IAlertService
{
    private readonly EventMonitoringDbContext _context;
    private readonly IIncidentService _incidentService;

    public AlertService(
        EventMonitoringDbContext context,
        IIncidentService incidentService)
    {
        _context = context;
        _incidentService = incidentService;
    }

    public async Task<IReadOnlyList<AlertRuleResponse>> GetRulesAsync()
    {
        var rules = await _context.AlertRules
            .Include(rule => rule.Source)
            .OrderBy(rule => rule.Id)
            .ToListAsync();

        return rules.Select(rule => new AlertRuleResponse(
            rule.Id,
            rule.Name,
            rule.SourceId,
            rule.Source?.Name,
            rule.MetricName,
            rule.Operator,
            rule.Threshold,
            rule.TimeWindowMinutes,
            rule.Severity,
            rule.IsActive
        )).ToList();
    }

    public async Task<AlertRuleResponse> CreateRuleAsync(
        CreateAlertRuleRequest request)
    {
        var rule = new Domain.Entities.AlertRule
        {
            Name = request.Name,
            SourceId = request.SourceId,
            MetricName = request.MetricName,
            Operator = request.Operator,
            Threshold = request.Threshold,
            TimeWindowMinutes = request.TimeWindowMinutes,
            Severity = request.Severity
        };

        _context.AlertRules.Add(rule);
        await _context.SaveChangesAsync();

        var source = request.SourceId is null
            ? null
            : await _context.EventSources
                .FirstOrDefaultAsync(item => item.Id == request.SourceId);

        return new AlertRuleResponse(
            rule.Id,
            rule.Name,
            rule.SourceId,
            source?.Name,
            rule.MetricName,
            rule.Operator,
            rule.Threshold,
            rule.TimeWindowMinutes,
            rule.Severity,
            rule.IsActive
        );
    }

    public async Task EvaluateRulesAsync()
    {
        var rules = await _context.AlertRules
            .Where(rule => rule.IsActive)
            .ToListAsync();

        foreach (var rule in rules)
        {
            var from = DateTime.UtcNow.AddMinutes(
                -rule.TimeWindowMinutes
            );

            var query = _context.Metrics
                .Where(metric =>
                    metric.RecordedAt >= from &&
                    metric.MetricName == rule.MetricName);

            if (rule.SourceId is not null)
            {
                query = query.Where(metric =>
                    metric.SourceId == rule.SourceId);
            }

            var average = await query
                .Select(metric => (double?)metric.MetricValue)
                .AverageAsync();

            if (average is null)
            {
                continue;
            }

            var isTriggered = rule.Operator switch
            {
                ">" => average > rule.Threshold,
                "<" => average < rule.Threshold,
                ">=" => average >= rule.Threshold,
                "<=" => average <= rule.Threshold,
                "=" => Math.Abs(
                    average.Value - rule.Threshold) < 0.0001,
                _ => false
            };

            if (!isTriggered)
            {
                continue;
            }

            var duplicateExists = await _context.Alerts
                .AnyAsync(alert =>
                    alert.AlertRuleId == rule.Id &&
                    alert.Status == "Open" &&
                    alert.TriggeredAt >= from);

            if (duplicateExists)
            {
                continue;
            }

            var alert = new Domain.Entities.Alert
            {
                AlertRuleId = rule.Id,
                SourceId = rule.SourceId,
                Message = $"{rule.Name}: середнє значення {rule.MetricName} " +
                          $"= {average:F2}, що перевищує поріг {rule.Threshold}.",
                Severity = rule.Severity
            };

            _context.Alerts.Add(alert);
            await _context.SaveChangesAsync();

            await _incidentService.CreateFromAlertAsync(alert);
        }
    }

    public async Task<IReadOnlyList<AlertResponse>> GetAlertsAsync()
    {
        var alerts = await _context.Alerts
            .Include(alert => alert.AlertRule)
            .Include(alert => alert.Source)
            .OrderByDescending(alert => alert.TriggeredAt)
            .Take(100)
            .ToListAsync();

        return alerts.Select(alert => new AlertResponse(
            alert.Id,
            alert.AlertRuleId,
            alert.AlertRule?.Name ?? string.Empty,
            alert.SourceId,
            alert.Source?.Name,
            alert.Message,
            alert.Severity,
            alert.Status,
            alert.TriggeredAt,
            alert.ResolvedAt
        )).ToList();
    }

    public async Task ResolveAlertAsync(int id)
    {
        var alert = await _context.Alerts
            .FirstOrDefaultAsync(item => item.Id == id);

        if (alert is null)
        {
            throw new InvalidOperationException("Алерт не знайдено.");
        }

        alert.Status = "Resolved";
        alert.ResolvedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
    }
}