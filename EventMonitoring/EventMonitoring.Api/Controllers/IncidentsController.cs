using System.Security.Claims;
using EventMonitoring.Api.Application.Interfaces;
using EventMonitoring.Api.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventMonitoring.Api.Controllers;

[ApiController]
[Route("api/incidents")]
[Authorize]
public class IncidentsController : ControllerBase
{
    private readonly IIncidentService _incidentService;

    public IncidentsController(IIncidentService incidentService)
    {
        _incidentService = incidentService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Incident>>> Get()
    {
        var incidents = await _incidentService.GetAsync();

        return Ok(incidents);
    }

    [HttpPatch("{id}/status")]
    [Authorize(Roles = "Admin,Operator")]
    public async Task<IActionResult> UpdateStatus(
        int id,
        [FromBody] UpdateIncidentStatusRequest request)
    {
        var userId = int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );

        await _incidentService.UpdateStatusAsync(
            id,
            request.Status,
            userId
        );

        return NoContent();
    }
}

public record UpdateIncidentStatusRequest(
    string Status
);