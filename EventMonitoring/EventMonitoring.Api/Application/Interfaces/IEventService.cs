using EventMonitoring.Api.Application.DTOs;

namespace EventMonitoring.Api.Application.Interfaces;

public interface IEventService
{
    Task<EventResponse> CreateAsync(CreateEventRequest request);

    Task<PagedResponse<EventResponse>> GetAsync(EventFilterRequest filter);
}