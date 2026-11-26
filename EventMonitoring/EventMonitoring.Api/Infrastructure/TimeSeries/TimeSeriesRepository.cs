using Dapper;
using EventMonitoring.Api.Application.DTOs;
using EventMonitoring.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace EventMonitoring.Api.Infrastructure.TimeSeries;

public class TimeSeriesRepository : ITimeSeriesRepository
{
    private readonly EventMonitoringDbContext _context;

    public TimeSeriesRepository(EventMonitoringDbContext context)
    {
        _context = context;
    }

    private async Task<NpgsqlConnection> GetOpenConnectionAsync(
        CancellationToken cancellationToken = default)
    {
        var connection = (NpgsqlConnection)_context.Database.GetDbConnection();

        if (connection.State != System.Data.ConnectionState.Open)
        {
            await connection.OpenAsync(cancellationToken);
        }

        return connection;
    }

    public async Task<IReadOnlyList<TimeSeriesPoint>>
    GetAverageTimeSeriesAsync(TimeSeriesRequest request)
    {
        var connection = await GetOpenConnectionAsync();

        var allowedIntervals = new Dictionary<string, string>
        {
            ["1 minute"] = "1 minute",
            ["5 minutes"] = "5 minutes",
            ["15 minutes"] = "15 minutes",
            ["30 minutes"] = "30 minutes",
            ["1 hour"] = "1 hour",
            ["6 hours"] = "6 hours",
            ["1 day"] = "1 day"
        };

        if (!allowedIntervals.TryGetValue(
                request.Interval,
                out var interval))
        {
            interval = "5 minutes";
        }

        var sql = $"""
        SELECT
            time_bucket(INTERVAL '{interval}', recorded_at) AS "Time",
            AVG(metric_value) AS "Value"
        FROM metrics
        WHERE source_id = @sourceId
          AND metric_name = @metricName
          AND recorded_at >= @from
          AND recorded_at <= @to
        GROUP BY time_bucket(INTERVAL '{interval}', recorded_at)
        ORDER BY "Time"
        """;

        var result = await connection.QueryAsync<TimeSeriesPoint>(
            sql,
            new
            {
                sourceId = request.SourceId,
                metricName = request.MetricName,
                from = request.From,
                to = request.To
            });

        return result.ToList();
    }

    public async Task<IReadOnlyList<EventsByHour>> GetEventsByHourAsync(
        DateTime from,
        DateTime to)
    {
        var connection = await GetOpenConnectionAsync();

        var sql = """
            SELECT
                time_bucket('1 hour', occurred_at) AS "Hour",
                COUNT(*) AS "EventCount",
                COUNT(*) FILTER (WHERE severity >= 3) AS "CriticalCount"
            FROM events
            WHERE occurred_at >= @from
              AND occurred_at <= @to
            GROUP BY time_bucket('1 hour', occurred_at)
            ORDER BY "Hour"
            """;

        var result = await connection.QueryAsync<EventsByHour>(
            sql,
            new { from, to });

        return result.ToList();
    }

    public async Task<DashboardOverview> GetDashboardOverviewAsync()
    {
        var connection = await GetOpenConnectionAsync();

        var sql = """
            SELECT
                (SELECT COUNT(*)
                 FROM events
                 WHERE occurred_at >= NOW() - INTERVAL '24 hours')
                    AS "TotalEvents",

                (SELECT COUNT(*)
                 FROM events
                 WHERE occurred_at >= NOW() - INTERVAL '24 hours'
                   AND severity >= 3)
                    AS "CriticalEvents",

                (SELECT COUNT(*)
                 FROM alerts
                 WHERE status = 'Open')
                    AS "OpenAlerts",

                (SELECT COUNT(*)
                 FROM incidents
                 WHERE status = 'Open')
                    AS "OpenIncidents",

                (SELECT COUNT(*)
                 FROM event_sources
                 WHERE is_active)
                    AS "ActiveSources",

                (SELECT COALESCE(AVG(metric_value), 0)
                 FROM metrics
                 WHERE metric_name = 'cpu_usage'
                   AND recorded_at >= NOW() - INTERVAL '24 hours')
                    AS "AverageCpuUsage",

                (SELECT COALESCE(AVG(metric_value), 0)
                 FROM metrics
                 WHERE metric_name = 'temperature'
                   AND recorded_at >= NOW() - INTERVAL '24 hours')
                    AS "AverageTemperature"
            """;

        var result = await connection
            .QueryFirstAsync<DashboardOverview>(sql);

        return result;
    }
}