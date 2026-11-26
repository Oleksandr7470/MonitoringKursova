namespace EventMonitoring.Api.Domain.Entities;

public class Alert
{
    public int Id { get; set; }

    public int AlertRuleId { get; set; }

    public int? SourceId { get; set; }

    public string Message { get; set; } = string.Empty;

    public int Severity { get; set; }

    public string Status { get; set; } = "Open";

    public DateTime TriggeredAt { get; set; } = DateTime.UtcNow;

    public DateTime? ResolvedAt { get; set; }

    public AlertRule? AlertRule { get; set; }

    public EventSource? Source { get; set; }
}