namespace Backend.Models;

public sealed class User
{
    public long Id { get; set; }

    public string Login { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public Role RoleReference { get; set; } = null!;

    public string PasswordHash { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTimeOffset CreatedAt { get; set; }

    public ICollection<Ticket> CreatedRequests { get; set; } = new List<Ticket>();

    public ICollection<Ticket> AssignedRequests { get; set; } = new List<Ticket>();
}
