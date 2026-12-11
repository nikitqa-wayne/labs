namespace Backend.Models;

public sealed class Ticket
{
    public long Id { get; set; }

    public string RequestNumber { get; set; } = string.Empty;

    public string Purpose { get; set; } = string.Empty;

    public long ContourId { get; set; }

    public string Justification { get; set; } = string.Empty;

    public string Status { get; set; } = "New";
}
