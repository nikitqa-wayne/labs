namespace Backend.Models;

public sealed class Ticket
{
    public long Id { get; set; }

    public string RequestNumber { get; set; } = string.Empty;

    public string Purpose { get; set; } = string.Empty;

    public long ContourId { get; set; }

    public string Justification { get; set; } = string.Empty;

    public string Status { get; set; } = "New";

    public AccessStatus StatusReference { get; set; } = null!;

    public long CreatedByUserId { get; set; }

    public long? AssigneeUserId { get; set; }

    public string? CancelReason { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public NetworkContour Contour { get; set; } = null!;

    public User CreatedBy { get; set; } = null!;

    public User? Assignee { get; set; }
}
