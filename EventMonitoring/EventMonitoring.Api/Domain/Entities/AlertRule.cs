namespace EventMonitoring.Api.Domain.Entities;

public class AlertRule
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int? SourceId { get; set; }

    public string? MetricName { get; set; }

    public string Operator { get; set; } = ">";

    public double Threshold { get; set; }

    public int TimeWindowMinutes { get; set; } = 5;

    public int Severity { get; set; } = 2;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public EventSource? Source { get; set; }
}