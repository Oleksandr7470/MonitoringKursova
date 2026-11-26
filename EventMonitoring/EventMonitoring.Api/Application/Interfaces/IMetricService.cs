using EventMonitoring.Api.Application.DTOs;

namespace EventMonitoring.Api.Application.Interfaces;

public interface IMetricService
{
    Task<MetricResponse> CreateAsync(CreateMetricRequest request);

    Task<IReadOnlyList<TimeSeriesPoint>> GetTimeSeriesAsync(
        TimeSeriesRequest request);
}