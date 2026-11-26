using EventMonitoring.Api.Application.DTOs;

namespace EventMonitoring.Api.Infrastructure.TimeSeries;

public interface ITimeSeriesRepository
{
    Task<IReadOnlyList<TimeSeriesPoint>> GetAverageTimeSeriesAsync(
        TimeSeriesRequest request);

    Task<IReadOnlyList<EventsByHour>> GetEventsByHourAsync(
        DateTime from,
        DateTime to);

    Task<DashboardOverview> GetDashboardOverviewAsync();
}