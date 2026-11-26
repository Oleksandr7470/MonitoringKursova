namespace EventMonitoring.Api.Application.DTOs;

public record CreateMetricRequest(
    int SourceId,
    string MetricName,
    double MetricValue,
    string? Unit
);

public record MetricResponse(
    long MetricId,
    DateTime RecordedAt,
    int SourceId,
    string SourceName,
    string MetricName,
    double MetricValue,
    string? Unit
);

public class TimeSeriesPoint
{
    public DateTime Time { get; set; }

    public double Value { get; set; }
}

public record TimeSeriesRequest(
    int SourceId,
    string MetricName,
    DateTime From,
    DateTime To,
    string Interval = "5 minutes"
);