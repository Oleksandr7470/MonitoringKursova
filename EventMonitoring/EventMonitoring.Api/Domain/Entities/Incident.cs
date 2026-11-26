namespace EventMonitoring.Api.Domain.Entities;

public class Incident
{
    public int Id { get; set; }

    public int? AlertId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string Status { get; set; } = "Open";

    public int? AssignedTo { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? ClosedAt { get; set; }

    public Alert? Alert { get; set; }

    public User? Assignee { get; set; }
}