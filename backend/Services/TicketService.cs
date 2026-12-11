using Backend.Models;

namespace Backend.Services;

public sealed class TicketService : ITicketService
{
    private static readonly HashSet<string> AllowedStatuses = new(StringComparer.Ordinal)
    {
        "New",
        "InProgress",
        "Closed",
        "Cancelled",
    };

    private readonly object _gate = new();
    private readonly List<Ticket> _tickets = new();
    private long _nextId = 1;

    public string GetStorageDescription()
    {
        return "in-memory (ЛР8; после перезапуска данные пропадут)";
    }

    public IReadOnlyList<Ticket> GetAll()
    {
        lock (_gate)
        {
            return _tickets.Select(Clone).ToList();
        }
    }

    public Ticket? GetById(long id)
    {
        lock (_gate)
        {
            var ticket = _tickets.FirstOrDefault(item => item.Id == id);
            return ticket is null ? null : Clone(ticket);
        }
    }

    public TicketOperationResult Create(string purpose, long contourId, string justification)
    {
        purpose = purpose?.Trim() ?? string.Empty;
        justification = justification?.Trim() ?? string.Empty;

        if (purpose.Length < 5 || purpose.Length > 80)
        {
            return new TicketOperationResult(
                TicketOperationStatus.ValidationError,
                Error: "Цель: от 5 до 80 символов.");
        }

        if (contourId <= 0)
        {
            return new TicketOperationResult(
                TicketOperationStatus.ValidationError,
                Error: "Контур: целое число больше нуля.");
        }

        if (justification.Length < 10 || justification.Length > 500)
        {
            return new TicketOperationResult(
                TicketOperationStatus.ValidationError,
                Error: "Обоснование: от 10 до 500 символов.");
        }

        lock (_gate)
        {
            var now = DateTimeOffset.UtcNow;
            var id = _nextId;
            _nextId += 1;

            var ticket = new Ticket
            {
                Id = id,
                RequestNumber = $"VPN-{now.Year}-{id:000}",
                Purpose = purpose,
                ContourId = contourId,
                Justification = justification,
                Status = "New",
                AssigneeUserId = null,
                CreatedAt = now,
                UpdatedAt = now,
            };

            _tickets.Add(ticket);
            return new TicketOperationResult(TicketOperationStatus.Success, Clone(ticket));
        }
    }

    public TicketOperationResult Assign(long id, long assigneeUserId)
    {
        if (assigneeUserId <= 0)
        {
            return new TicketOperationResult(
                TicketOperationStatus.ValidationError,
                Error: "Исполнитель: целое число больше нуля.");
        }

        lock (_gate)
        {
            var ticket = _tickets.FirstOrDefault(item => item.Id == id);
            if (ticket is null)
            {
                return new TicketOperationResult(
                    TicketOperationStatus.NotFound,
                    Error: $"Заявки с id={id} нет.");
            }

            if (ticket.Status != "New")
            {
                return new TicketOperationResult(
                    TicketOperationStatus.Conflict,
                    Error: "Назначить исполнителя можно только новой заявке.");
            }

            ticket.AssigneeUserId = assigneeUserId;
            ticket.UpdatedAt = DateTimeOffset.UtcNow;

            return new TicketOperationResult(TicketOperationStatus.Success, Clone(ticket));
        }
    }

    public TicketOperationResult ChangeStatus(long id, string status, long? currentUserId)
    {
        status = status?.Trim() ?? string.Empty;

        if (!AllowedStatuses.Contains(status))
        {
            return new TicketOperationResult(
                TicketOperationStatus.ValidationError,
                Error: "Допустимые статусы: New, InProgress, Closed, Cancelled.");
        }

        lock (_gate)
        {
            var ticket = _tickets.FirstOrDefault(item => item.Id == id);
            if (ticket is null)
            {
                return new TicketOperationResult(
                    TicketOperationStatus.NotFound,
                    Error: $"Заявки с id={id} нет.");
            }

            if (ticket.Status == status)
            {
                return new TicketOperationResult(
                    TicketOperationStatus.Conflict,
                    Error: "Этот статус уже установлен.");
            }

            if (ticket.Status is "Closed" or "Cancelled")
            {
                return new TicketOperationResult(
                    TicketOperationStatus.Conflict,
                    Error: "Заявка находится в конечном статусе.");
            }

            var allowed = (ticket.Status, status) switch
            {
                ("New", "InProgress") => true,
                ("InProgress", "Closed") => true,
                ("New", "Cancelled") => true,
                ("InProgress", "Cancelled") => true,
                _ => false,
            };

            if (!allowed)
            {
                return new TicketOperationResult(
                    TicketOperationStatus.Conflict,
                    Error: $"Переход {ticket.Status} → {status} запрещён.");
            }

            var requiresAssignee =
                status is "InProgress" or "Closed" ||
                (status == "Cancelled" && ticket.Status == "InProgress");

            if (requiresAssignee && ticket.AssigneeUserId is null)
            {
                return new TicketOperationResult(
                    TicketOperationStatus.Conflict,
                    Error: "Сначала назначьте исполнителя.");
            }

            if (requiresAssignee &&
                currentUserId.HasValue &&
                ticket.AssigneeUserId != currentUserId)
            {
                return new TicketOperationResult(
                    TicketOperationStatus.Conflict,
                    Error: "Менять статус может только назначенный исполнитель.");
            }

            ticket.Status = status;
            ticket.UpdatedAt = DateTimeOffset.UtcNow;

            return new TicketOperationResult(TicketOperationStatus.Success, Clone(ticket));
        }
    }

    private static Ticket Clone(Ticket ticket)
    {
        return new Ticket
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
