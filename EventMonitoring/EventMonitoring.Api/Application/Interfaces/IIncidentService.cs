using EventMonitoring.Api.Application.DTOs;
using EventMonitoring.Api.Domain.Entities;

namespace EventMonitoring.Api.Application.Interfaces;

public interface IIncidentService
{
    Task<IReadOnlyList<IncidentResponse>> GetAsync();

    Task<Incident> CreateFromAlertAsync(Alert alert);

    Task UpdateStatusAsync(int id, string status, int userId);
}