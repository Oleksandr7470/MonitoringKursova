using EventMonitoring.Api.Application.DTOs;
using EventMonitoring.Api.Application.Interfaces;
using EventMonitoring.Api.Domain.Entities;
using EventMonitoring.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EventMonitoring.Api.Application.Services;

public class IncidentService : IIncidentService
{
    private readonly EventMonitoringDbContext _context;

    public IncidentService(EventMonitoringDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<IncidentResponse>> GetAsync()
    {
        var incidents = await _context.Incidents
            .Include(incident => incident.Alert)
            .Include(incident => incident.Assignee)
            .OrderByDescending(incident => incident.CreatedAt)
            .ToListAsync();

        return incidents.Select(incident => new IncidentResponse(
            incident.Id,
            incident.AlertId,
            incident.Title,
            incident.Description,
            incident.Status,
            incident.AssignedTo,
            incident.Assignee?.FullName,
            incident.CreatedAt,
            incident.ClosedAt
        )).ToList();
    }

    public async Task<Incident> CreateFromAlertAsync(
        Domain.Entities.Alert alert)
    {
        var incident = new Incident
        {
            AlertId = alert.Id,
            Title = $"Інцидент: {alert.Message}",
            Description = "Інцидент створено автоматично на підставі алерту.",
            Status = "Open"
        };

        _context.Incidents.Add(incident);
        await _context.SaveChangesAsync();

        return incident;
    }

    public async Task UpdateStatusAsync(
        int id,
        string status,
        int userId)
    {
        var incident = await _context.Incidents
            .FirstOrDefaultAsync(item => item.Id == id);

        if (incident is null)
        {
            throw new InvalidOperationException(
                "Інцидент не знайдено."
            );
        }

        incident.Status = status;
        incident.AssignedTo = userId;

        if (status == "Closed")
        {
            incident.ClosedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
    }
}