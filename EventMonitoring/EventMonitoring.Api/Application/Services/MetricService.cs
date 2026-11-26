using EventMonitoring.Api.Application.DTOs;
using EventMonitoring.Api.Application.Interfaces;
using EventMonitoring.Api.Infrastructure.Persistence;
using EventMonitoring.Api.Infrastructure.TimeSeries;
using Microsoft.EntityFrameworkCore;

namespace EventMonitoring.Api.Application.Services;

public class MetricService : IMetricService
{
    private readonly EventMonitoringDbContext _context;
    private readonly ITimeSeriesRepository _timeSeriesRepository;

    public MetricService(
        EventMonitoringDbContext context,
        ITimeSeriesRepository timeSeriesRepository)
    {
        _context = context;
        _timeSeriesRepository = timeSeriesRepository;
    }

    public async Task<MetricResponse> CreateAsync(CreateMetricRequest request)
    {
        var source = await _context.EventSources
            .FirstOrDefaultAsync(item => item.Id == request.SourceId);

        if (source is null)
        {
            throw new InvalidOperationException("Джерело не існує.");
        }

        var entity = new Domain.Entities.MetricRecord
        {
            RecordedAt = DateTime.UtcNow,
            SourceId = request.SourceId,
            MetricName = request.MetricName,
            MetricValue = request.MetricValue,
            Unit = request.Unit
        };

        _context.Metrics.Add(entity);
        await _context.SaveChangesAsync();

        return new MetricResponse(
            entity.MetricId,
            entity.RecordedAt,
            entity.SourceId,
            source.Name,
            entity.MetricName,
            entity.MetricValue,
            entity.Unit
        );
    }

    public Task<IReadOnlyList<TimeSeriesPoint>> GetTimeSeriesAsync(
        TimeSeriesRequest request)
    {
        return _timeSeriesRepository.GetAverageTimeSeriesAsync(request);
    }
}