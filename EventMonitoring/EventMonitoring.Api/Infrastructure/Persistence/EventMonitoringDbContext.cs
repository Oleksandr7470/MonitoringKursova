using EventMonitoring.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EventMonitoring.Api.Infrastructure.Persistence;

public class EventMonitoringDbContext : DbContext
{
    public EventMonitoringDbContext(
        DbContextOptions<EventMonitoringDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    public DbSet<EventSource> EventSources => Set<EventSource>();

    public DbSet<EventType> EventTypes => Set<EventType>();

    public DbSet<EventRecord> Events => Set<EventRecord>();

    public DbSet<MetricRecord> Metrics => Set<MetricRecord>();

    public DbSet<AlertRule> AlertRules => Set<AlertRule>();

    public DbSet<Alert> Alerts => Set<Alert>();

    public DbSet<Incident> Incidents => Set<Incident>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");

            entity.Property(item => item.Id).HasColumnName("id");
            entity.Property(item => item.Email).HasColumnName("email");
            entity.Property(item => item.PasswordHash).HasColumnName("password_hash");
            entity.Property(item => item.FullName).HasColumnName("full_name");
            entity.Property(item => item.Role).HasColumnName("role");
            entity.Property(item => item.CreatedAt).HasColumnName("created_at");

            entity.HasIndex(item => item.Email).IsUnique();
        });

        modelBuilder.Entity<EventSource>(entity =>
        {
            entity.ToTable("event_sources");

            entity.Property(item => item.Id).HasColumnName("id");
            entity.Property(item => item.Name).HasColumnName("name");
            entity.Property(item => item.Description).HasColumnName("description");
            entity.Property(item => item.SourceType).HasColumnName("source_type");
            entity.Property(item => item.IsActive).HasColumnName("is_active");
            entity.Property(item => item.CreatedAt).HasColumnName("created_at");
        });

        modelBuilder.Entity<EventType>(entity =>
        {
            entity.ToTable("event_types");

            entity.Property(item => item.Id).HasColumnName("id");
            entity.Property(item => item.Name).HasColumnName("name");
            entity.Property(item => item.Description).HasColumnName("description");

            entity.HasIndex(item => item.Name).IsUnique();
        });

        modelBuilder.Entity<EventRecord>(entity =>
        {
            entity.ToTable("events");

            entity.HasKey(item => new { item.EventId, item.OccurredAt });

            entity.Property(item => item.EventId)
                .HasColumnName("event_id")
                .ValueGeneratedOnAdd()
                .UseIdentityByDefaultColumn();
            entity.Property(item => item.OccurredAt).HasColumnName("occurred_at");
            entity.Property(item => item.SourceId).HasColumnName("source_id");
            entity.Property(item => item.EventTypeId).HasColumnName("event_type_id");
            entity.Property(item => item.Severity).HasColumnName("severity");
            entity.Property(item => item.Message).HasColumnName("message");
            entity.Property(item => item.Payload).HasColumnName("payload");
            entity.Property(item => item.CreatedAt).HasColumnName("created_at");

            entity.HasOne(item => item.Source)
                .WithMany()
                .HasForeignKey(item => item.SourceId);

            entity.HasOne(item => item.EventType)
                .WithMany()
                .HasForeignKey(item => item.EventTypeId);
        });

        modelBuilder.Entity<MetricRecord>(entity =>
        {
            entity.ToTable("metrics");

            entity.HasKey(item => new { item.MetricId, item.RecordedAt });

            entity.Property(item => item.MetricId)
                .HasColumnName("metric_id")
                .ValueGeneratedOnAdd()
                .UseIdentityByDefaultColumn();
            entity.Property(item => item.RecordedAt).HasColumnName("recorded_at");
            entity.Property(item => item.SourceId).HasColumnName("source_id");
            entity.Property(item => item.MetricName).HasColumnName("metric_name");
            entity.Property(item => item.MetricValue).HasColumnName("metric_value");
            entity.Property(item => item.Unit).HasColumnName("unit");
            entity.Property(item => item.CreatedAt).HasColumnName("created_at");

            entity.HasOne(item => item.Source)
                .WithMany()
                .HasForeignKey(item => item.SourceId);
        });

        modelBuilder.Entity<AlertRule>(entity =>
        {
            entity.ToTable("alert_rules");

            entity.Property(item => item.Id).HasColumnName("id");
            entity.Property(item => item.Name).HasColumnName("name");
            entity.Property(item => item.SourceId).HasColumnName("source_id");
            entity.Property(item => item.MetricName).HasColumnName("metric_name");
            entity.Property(item => item.Operator).HasColumnName("operator");
            entity.Property(item => item.Threshold).HasColumnName("threshold");
            entity.Property(item => item.TimeWindowMinutes).HasColumnName("time_window_minutes");
            entity.Property(item => item.Severity).HasColumnName("severity");
            entity.Property(item => item.IsActive).HasColumnName("is_active");
            entity.Property(item => item.CreatedAt).HasColumnName("created_at");

            entity.HasOne(item => item.Source)
                .WithMany()
                .HasForeignKey(item => item.SourceId);
        });

        modelBuilder.Entity<Alert>(entity =>
        {
            entity.ToTable("alerts");

            entity.Property(item => item.Id).HasColumnName("id");
            entity.Property(item => item.AlertRuleId).HasColumnName("alert_rule_id");
            entity.Property(item => item.SourceId).HasColumnName("source_id");
            entity.Property(item => item.Message).HasColumnName("message");
            entity.Property(item => item.Severity).HasColumnName("severity");
            entity.Property(item => item.Status).HasColumnName("status");
            entity.Property(item => item.TriggeredAt).HasColumnName("triggered_at");
            entity.Property(item => item.ResolvedAt).HasColumnName("resolved_at");

            entity.HasOne(item => item.AlertRule)
                .WithMany()
                .HasForeignKey(item => item.AlertRuleId);

            entity.HasOne(item => item.Source)
                .WithMany()
                .HasForeignKey(item => item.SourceId);
        });

        modelBuilder.Entity<Incident>(entity =>
        {
            entity.ToTable("incidents");

            entity.Property(item => item.Id).HasColumnName("id");
            entity.Property(item => item.AlertId).HasColumnName("alert_id");
            entity.Property(item => item.Title).HasColumnName("title");
            entity.Property(item => item.Description).HasColumnName("description");
            entity.Property(item => item.Status).HasColumnName("status");
            entity.Property(item => item.AssignedTo).HasColumnName("assigned_to");
            entity.Property(item => item.CreatedBy).HasColumnName("created_by");
            entity.Property(item => item.CreatedAt).HasColumnName("created_at");
            entity.Property(item => item.ClosedAt).HasColumnName("closed_at");

            entity.HasOne(item => item.Alert)
                .WithMany()
                .HasForeignKey(item => item.AlertId);

            entity.HasOne(item => item.Assignee)
                .WithMany()
                .HasForeignKey(item => item.AssignedTo);
        });
    }
}