using Backend.Data;
using Backend.Models;
using Microsoft.EntityFrameworkCore;
using Npgsql;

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

    private readonly AppDbContext _db;

    public TicketService(AppDbContext db)
    {
        _db = db;
    }

    public string GetStorageDescription()
    {
        return "PostgreSQL via EF Core + JWT (ЛР12)";
    }

    public IReadOnlyList<Ticket> GetAll(long currentUserId, bool canViewAll)
    {
        var query = _db.AccessRequests.AsNoTracking();

        if (!canViewAll)
        {
            query = query.Where(ticket => ticket.CreatedByUserId == currentUserId);
        }

        return query
            .OrderBy(ticket => ticket.Id)
            .ToList();
    }

    public Ticket? GetById(long id)
    {
        return _db.AccessRequests
            .AsNoTracking()
            .FirstOrDefault(ticket => ticket.Id == id);
    }

    public TicketOperationResult Create(
        string purpose,
        long contourId,
        string justification,
        long createdByUserId)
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

        if (!_db.NetworkContours.Any(contour => contour.Id == contourId && contour.IsActive))
        {
            return new TicketOperationResult(
                TicketOperationStatus.ValidationError,
                Error: $"Контура с id={contourId} нет или он неактивен.");
        }

        if (justification.Length < 10 || justification.Length > 500)
        {
            return new TicketOperationResult(
                TicketOperationStatus.ValidationError,
                Error: "Обоснование: от 10 до 500 символов.");
        }

        var now = DateTimeOffset.UtcNow;
        var nextNumber = (_db.AccessRequests.Max(ticket => (long?)ticket.Id) ?? 0) + 1;

        var ticket = new Ticket
        {
            RequestNumber = $"VPN-{now.Year}-{nextNumber:000}",
            Purpose = purpose,
            ContourId = contourId,
            Justification = justification,
            Status = "New",
            CreatedByUserId = createdByUserId,
            AssigneeUserId = null,
            CancelReason = null,
            CreatedAt = now,
            UpdatedAt = now,
        };

        _db.AccessRequests.Add(ticket);

        try
        {
            _db.SaveChanges();
        }
        catch (DbUpdateException exception) when (IsUniqueViolation(exception))
        {
            return new TicketOperationResult(
                TicketOperationStatus.Conflict,
                Error: "Заявка с таким номером уже существует.");
        }

        return new TicketOperationResult(TicketOperationStatus.Success, ticket);
    }

    public TicketOperationResult Assign(long id, long assigneeUserId)
    {
        if (assigneeUserId <= 0)
        {
            return new TicketOperationResult(
                TicketOperationStatus.ValidationError,
                Error: "Исполнитель: целое число больше нуля.");
        }

        var ticket = _db.AccessRequests.FirstOrDefault(item => item.Id == id);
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

        var assignee = _db.Users
            .FirstOrDefault(user => user.Id == assigneeUserId);

        if (assignee is null)
        {
            return new TicketOperationResult(
                TicketOperationStatus.NotFound,
                Error: $"Пользователя с id={assigneeUserId} нет.");
        }

        if (!assignee.IsActive)
        {
            return new TicketOperationResult(
                TicketOperationStatus.Conflict,
                Error: "Пользователь неактивен и не может быть исполнителем.");
        }

        if (assignee.Role != "SecurityAdmin")
        {
            return new TicketOperationResult(
                TicketOperationStatus.Conflict,
                Error: "Исполнителем может быть только администратор ИБ.");
        }

        ticket.AssigneeUserId = assigneeUserId;
        ticket.UpdatedAt = DateTimeOffset.UtcNow;
        _db.SaveChanges();

        return new TicketOperationResult(TicketOperationStatus.Success, ticket);
    }

    public TicketOperationResult ChangeStatus(long id, string status, long currentUserId)
    {
        status = status?.Trim() ?? string.Empty;

        if (!AllowedStatuses.Contains(status))
        {
            return new TicketOperationResult(
                TicketOperationStatus.ValidationError,
                Error: "Допустимые статусы: New, InProgress, Closed, Cancelled.");
        }

        var ticket = _db.AccessRequests.FirstOrDefault(item => item.Id == id);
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

        if (requiresAssignee && ticket.AssigneeUserId != currentUserId)
        {
            return new TicketOperationResult(
                TicketOperationStatus.Forbidden,
                Error: "Менять статус может только назначенный исполнитель.");
        }

        ticket.Status = status;

        // В ЛР8 причина отмены не входила в JSON. На время до ЛР11
        // сохраняем понятную причину по умолчанию, чтобы CHECK из ЛР9
        // не превращал отмену в 500.
        if (status == "Cancelled" && string.IsNullOrWhiteSpace(ticket.CancelReason))
        {
            ticket.CancelReason = "Отменено без указания причины.";
        }

        ticket.UpdatedAt = DateTimeOffset.UtcNow;
        _db.SaveChanges();

        return new TicketOperationResult(TicketOperationStatus.Success, ticket);
    }

    private static bool IsUniqueViolation(DbUpdateException exception)
    {
        return exception.InnerException is PostgresException
        {
            SqlState: "23505",
        };
    }
}
