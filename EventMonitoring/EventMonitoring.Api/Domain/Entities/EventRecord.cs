namespace EventMonitoring.Api.Domain.Entities;

public class EventRecord
{
    public long EventId { get; set; }

    public DateTime OccurredAt { get; set; }

    public int SourceId { get; set; }

    public int EventTypeId { get; set; }

    public int Severity { get; set; }

    public string? Message { get; set; }

    public string? Payload { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public EventSource? Source { get; set; }

    public EventType? EventType { get; set; }
}