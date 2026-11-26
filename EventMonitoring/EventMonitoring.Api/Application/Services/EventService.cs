using EventMonitoring.Api.Application.DTOs;
using EventMonitoring.Api.Application.Interfaces;
using EventMonitoring.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EventMonitoring.Api.Application.Services;

public class EventService : IEventService
{
    private readonly EventMonitoringDbContext _context;

    public EventService(EventMonitoringDbContext context)
    {
        _context = context;
    }

    public async Task<EventResponse> CreateAsync(CreateEventRequest request)
    {
        var source = await _context.EventSources
            .FirstOrDefaultAsync(item => item.Id == request.SourceId);

        var eventType = await _context.EventTypes
            .FirstOrDefaultAsync(item => item.Id == request.EventTypeId);

        if (source is null || eventType is null)
        {
            throw new InvalidOperationException(
                "Джерело або тип події не існує."
            );
        }

        var entity = new Domain.Entities.EventRecord
        {
            OccurredAt = DateTime.UtcNow,
            SourceId = request.SourceId,
            EventTypeId = request.EventTypeId,
            Severity = request.Severity,
            Message = request.Message,
            Payload = request.Payload
        };

        _context.Events.Add(entity);
        await _context.SaveChangesAsync();

        return new EventResponse(
            entity.EventId,
            entity.OccurredAt,
            entity.SourceId,
            source.Name,
            entity.EventTypeId,
            eventType.Name,
            entity.Severity,
            entity.Message,
            entity.Payload
        );
    }

    public async Task<PagedResponse<EventResponse>> GetAsync(
        EventFilterRequest filter)
    {
        var query = _context.Events
            .Include(item => item.Source)
            .Include(item => item.EventType)
            .AsQueryable();

        if (filter.SourceId is not null)
        {
            query = query.Where(item => item.SourceId == filter.SourceId);
        }

        if (filter.EventTypeId is not null)
        {
            query = query.Where(item => item.EventTypeId == filter.EventTypeId);
        }

        if (filter.MinSeverity is not null)
        {
            query = query.Where(item => item.Severity >= filter.MinSeverity);
        }

        if (filter.From is not null)
        {
            query = query.Where(item => item.OccurredAt >= filter.From);
        }

        if (filter.To is not null)
        {
            query = query.Where(item => item.OccurredAt <= filter.To);
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(item => item.OccurredAt)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(item => new EventResponse(
                item.EventId,
                item.OccurredAt,
                item.SourceId,
                item.Source!.Name,
                item.EventTypeId,
                item.EventType!.Name,
                item.Severity,
                item.Message,
                item.Payload
            ))
            .ToListAsync();

        return new PagedResponse<EventResponse>(
            items,
            filter.Page,
            filter.PageSize,
            totalCount
        );
    }
}