using EventMonitoring.Api.Application.DTOs;
using EventMonitoring.Api.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventMonitoring.Api.Controllers;

[ApiController]
[Route("api/metrics")]
[Authorize]
public class MetricsController : ControllerBase
{
    private readonly IMetricService _metricService;

    public MetricsController(IMetricService metricService)
    {
        _metricService = metricService;
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Operator")]
    public async Task<ActionResult<MetricResponse>> Create(
        [FromBody] CreateMetricRequest request)
    {
        var result = await _metricService.CreateAsync(request);

        return Ok(result);
    }

    [HttpGet("timeseries")]
    public async Task<ActionResult<IReadOnlyList<TimeSeriesPoint>>>
        GetTimeSeries([FromQuery] TimeSeriesRequest request)
    {
        var result = await _metricService.GetTimeSeriesAsync(request);

        return Ok(result);
    }
}