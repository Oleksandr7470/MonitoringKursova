namespace EventMonitoring.Api.Domain.Entities;

public class MetricRecord
{
    public long MetricId { get; set; }

    public DateTime RecordedAt { get; set; }

    public int SourceId { get; set; }

    public string MetricName { get; set; } = string.Empty;

    public double MetricValue { get; set; }

    public string? Unit { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public EventSource? Source { get; set; }
}