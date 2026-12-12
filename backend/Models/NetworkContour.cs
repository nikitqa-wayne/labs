namespace Backend.Models;

public sealed class NetworkContour
{
    public long Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Ticket> Requests { get; set; } = new List<Ticket>();
}
