using EventMonitoring.Api.Application.DTOs;
using EventMonitoring.Api.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventMonitoring.Api.Controllers;

[ApiController]
[Route("api/events")]
[Authorize]
public class EventsController : ControllerBase
{
    private readonly IEventService _eventService;

    public EventsController(IEventService eventService)
    {
        _eventService = eventService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResponse<EventResponse>>> Get(
        [FromQuery] EventFilterRequest filter)
    {
        var result = await _eventService.GetAsync(filter);

        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Operator")]
    public async Task<ActionResult<EventResponse>> Create(
        [FromBody] CreateEventRequest request)
    {
        try
        {
            var result = await _eventService.CreateAsync(request);

            return CreatedAtAction(
                nameof(Get),
                result
            );
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(new
            {
                message = exception.Message
            });
        }
    }
}