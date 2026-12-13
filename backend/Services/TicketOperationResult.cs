using Backend.Models;

namespace Backend.Services;

public enum TicketOperationStatus
{
    Success,
    NotFound,
    Conflict,
    Forbidden,
    ValidationError,
}

public sealed record TicketOperationResult(
    TicketOperationStatus Status,
    Ticket? Ticket = null,
    string? Error = null);
