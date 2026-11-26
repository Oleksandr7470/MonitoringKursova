using EventMonitoring.Api.Application.DTOs;
using EventMonitoring.Api.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventMonitoring.Api.Controllers;

[ApiController]
[Route("api/alerts")]
[Authorize]
public class AlertsController : ControllerBase
{
    private readonly IAlertService _alertService;

    public AlertsController(IAlertService alertService)
    {
        _alertService = alertService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AlertResponse>>> Get()
    {
        var result = await _alertService.GetAlertsAsync();

        return Ok(result);
    }

    [HttpGet("rules")]
    public async Task<ActionResult<IReadOnlyList<AlertRuleResponse>>>
        GetRules()
    {
        var result = await _alertService.GetRulesAsync();

        return Ok(result);
    }

    [HttpPost("rules")]
    [Authorize(Roles = "Admin,Analyst")]
    public async Task<ActionResult<AlertRuleResponse>> CreateRule(
        [FromBody] CreateAlertRuleRequest request)
    {
        var result = await _alertService.CreateRuleAsync(request);

        return Ok(result);
    }

    [HttpPatch("{id}/resolve")]
    [Authorize(Roles = "Admin,Operator")]
    public async Task<IActionResult> Resolve(int id)
    {
        await _alertService.ResolveAlertAsync(id);

        return NoContent();
    }
}