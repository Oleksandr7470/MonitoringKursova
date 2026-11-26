using EventMonitoring.Api.Application.DTOs;
using EventMonitoring.Api.Infrastructure.TimeSeries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventMonitoring.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly ITimeSeriesRepository _timeSeriesRepository;

    public DashboardController(
        ITimeSeriesRepository timeSeriesRepository)
    {
        _timeSeriesRepository = timeSeriesRepository;
    }

    [HttpGet("overview")]
    public async Task<ActionResult<DashboardOverview>> GetOverview()
    {
        var result = await _timeSeriesRepository
            .GetDashboardOverviewAsync();

        return Ok(result);
    }

    [HttpGet("events-by-hour")]
    public async Task<ActionResult<IReadOnlyList<EventsByHour>>>
        GetEventsByHour(
            [FromQuery] DateTime from,
            [FromQuery] DateTime to)
    {
        var result = await _timeSeriesRepository
            .GetEventsByHourAsync(from, to);

        return Ok(result);
    }
}