using Backend.Models;

namespace Backend.Dtos;

public sealed class AccessRequestResponse
{
    public long Id { get; init; }

    public string RequestNumber { get; init; } = string.Empty;

    public string Purpose { get; init; } = string.Empty;

    public long ContourId { get; init; }

    public string Justification { get; init; } = string.Empty;

    public string Status { get; init; } = "New";

    public long? AssigneeUserId { get; init; }

    public DateTimeOffset CreatedAt { get; init; }

    public DateTimeOffset UpdatedAt { get; init; }

    public static AccessRequestResponse FromTicket(Ticket ticket)
    {
        return new AccessRequestResponse
        {
            Id = ticket.Id,
            RequestNumber = ticket.RequestNumber,
            Purpose = ticket.Purpose,
            ContourId = ticket.ContourId,
            Justification = ticket.Justification,
            Status = ticket.Status,
            AssigneeUserId = ticket.AssigneeUserId,
            CreatedAt = ticket.CreatedAt,
            UpdatedAt = ticket.UpdatedAt,
        };
    }
}
