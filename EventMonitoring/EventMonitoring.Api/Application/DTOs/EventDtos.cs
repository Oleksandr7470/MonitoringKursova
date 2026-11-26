namespace EventMonitoring.Api.Application.DTOs;

public record CreateEventRequest(
    int SourceId,
    int EventTypeId,
    int Severity,
    string? Message,
    string? Payload
);

public record EventResponse(
    long EventId,
    DateTime OccurredAt,
    int SourceId,
    string SourceName,
    int EventTypeId,
    string EventTypeName,
    int Severity,
    string? Message,
    string? Payload
);

public record EventFilterRequest(
    int? SourceId,
    int? EventTypeId,
    int? MinSeverity,
    DateTime? From,
    DateTime? To,
    int Page = 1,
    int PageSize = 20
);

public record PagedResponse<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    int TotalCount
);