namespace Backend.Models;

public sealed class AccessStatus
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public ICollection<Ticket> Requests { get; set; } = new List<Ticket>();
}
