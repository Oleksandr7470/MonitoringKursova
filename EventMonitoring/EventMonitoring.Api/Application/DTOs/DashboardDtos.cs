namespace EventMonitoring.Api.Application.DTOs;

public class DashboardOverview
{
    public int TotalEvents { get; set; }

    public int CriticalEvents { get; set; }

    public int OpenAlerts { get; set; }

    public int OpenIncidents { get; set; }

    public int ActiveSources { get; set; }

    public double AverageCpuUsage { get; set; }

    public double AverageTemperature { get; set; }
}

public class EventsByHour
{
    public DateTime Hour { get; set; }

    public int EventCount { get; set; }

    public int CriticalCount { get; set; }
}

public record IncidentResponse(
    int Id,
    int? AlertId,
    string Title,
    string? Description,
    string Status,
    int? AssignedTo,
    string? AssigneeName,
    DateTime CreatedAt,
    DateTime? ClosedAt
);