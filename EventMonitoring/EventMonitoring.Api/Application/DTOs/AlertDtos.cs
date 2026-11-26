namespace EventMonitoring.Api.Application.DTOs;

public record CreateAlertRuleRequest(
    string Name,
    int? SourceId,
    string? MetricName,
    string Operator,
    double Threshold,
    int TimeWindowMinutes,
    int Severity
);

public record AlertRuleResponse(
    int Id,
    string Name,
    int? SourceId,
    string? SourceName,
    string? MetricName,
    string Operator,
    double Threshold,
    int TimeWindowMinutes,
    int Severity,
    bool IsActive
);

public record AlertResponse(
    int Id,
    int AlertRuleId,
    string RuleName,
    int? SourceId,
    string? SourceName,
    string Message,
    int Severity,
    string Status,
    DateTime TriggeredAt,
    DateTime? ResolvedAt
);