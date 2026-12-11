using Backend.Models;

namespace Backend.Services;

public interface ITicketService
{
    string GetStorageDescription();

    IReadOnlyList<Ticket> GetAll();

    Ticket? GetById(long id);

    TicketOperationResult Create(string purpose, long contourId, string justification);

    TicketOperationResult Assign(long id, long assigneeUserId);

    TicketOperationResult ChangeStatus(long id, string status, long? currentUserId);
}
