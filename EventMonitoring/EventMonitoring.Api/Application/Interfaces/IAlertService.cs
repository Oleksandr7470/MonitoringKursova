using EventMonitoring.Api.Application.DTOs;

namespace EventMonitoring.Api.Application.Interfaces;

public interface IAlertService
{
    Task<IReadOnlyList<AlertRuleResponse>> GetRulesAsync();

    Task<AlertRuleResponse> CreateRuleAsync(CreateAlertRuleRequest request);

    Task EvaluateRulesAsync();

    Task<IReadOnlyList<AlertResponse>> GetAlertsAsync();

    Task ResolveAlertAsync(int id);
}