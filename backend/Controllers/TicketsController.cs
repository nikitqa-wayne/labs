using System.Security.Claims;
using Backend.Dtos;
using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Authorize]
[Route("api/access-requests")]
public sealed class TicketsController : ControllerBase
{
    private readonly ITicketService _tickets;
    private readonly IHostEnvironment _environment;

    public TicketsController(ITicketService tickets, IHostEnvironment environment)
    {
        _tickets = tickets;
        _environment = environment;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AccessRequestResponse>), StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<AccessRequestResponse>> GetAll()
    {
        var canViewAll =
            User.IsInRole("SecurityAdmin") ||
            User.IsInRole("SecurityHead");

        var items = _tickets.GetAll(GetCurrentUserId(), canViewAll)
            .Select(AccessRequestResponse.FromTicket)
            .ToList();

        return Ok(items);
    }

    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(AccessRequestResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<AccessRequestResponse> GetById(long id)
    {
        var ticket = _tickets.GetById(id);
        if (ticket is null)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Заявка не найдена",
                detail: $"Заявки с id={id} нет.");
        }

        if (User.IsInRole("Employee") &&
            ticket.CreatedByUserId != GetCurrentUserId())
        {
            return Problem(
                statusCode: StatusCodes.Status403Forbidden,
                title: "Доступ запрещён",
                detail: "Заявка создана другим сотрудником.");
        }

        return Ok(AccessRequestResponse.FromTicket(ticket));
    }

    [HttpPost]
    [Authorize(Roles = "Employee")]
    [ProducesResponseType(typeof(AccessRequestResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public ActionResult<AccessRequestResponse> Create(
        [FromBody] CreateAccessRequestRequest request)
    {
        if (_environment.IsDevelopment() &&
            Request.Headers["X-Test-Crash"] == "1")
        {
            throw new InvalidOperationException("Учебный сбой при создании заявки.");
        }

        var result = _tickets.Create(
            request.Purpose?.Trim() ?? string.Empty,
            request.ContourId,
            request.Justification?.Trim() ?? string.Empty,
            GetCurrentUserId());

        if (result.Status == TicketOperationStatus.ValidationError)
        {
            return ValidationProblem(detail: result.Error);
        }

        if (result.Status == TicketOperationStatus.Conflict)
        {
            return Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Конфликт состояния",
                detail: result.Error);
        }

        var created = AccessRequestResponse.FromTicket(result.Ticket!);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPatch("{id:long}/assignee")]
    [Authorize(Roles = "SecurityAdmin")]
    [ProducesResponseType(typeof(AccessRequestResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public ActionResult<AccessRequestResponse> Assign(
        long id,
        [FromBody] AssignAccessRequestRequest request)
    {
        var result = _tickets.Assign(id, request.AssigneeUserId);
        return result.Status switch
        {
            TicketOperationStatus.Success => Ok(
                AccessRequestResponse.FromTicket(result.Ticket!)),
            TicketOperationStatus.NotFound => Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Заявка не найдена",
                detail: result.Error),
            TicketOperationStatus.ValidationError => Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Ошибка валидации",
                detail: result.Error),
            _ => Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Конфликт состояния",
                detail: result.Error),
        };
    }

    [HttpPatch("{id:long}/status")]
    [Authorize(Roles = "SecurityAdmin")]
    [ProducesResponseType(typeof(AccessRequestResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public ActionResult<AccessRequestResponse> ChangeStatus(
        long id,
        [FromBody] ChangeStatusRequest request)
    {
        var result = _tickets.ChangeStatus(
            id,
            request.Status,
            GetCurrentUserId());

        return result.Status switch
        {
            TicketOperationStatus.Success => Ok(
                AccessRequestResponse.FromTicket(result.Ticket!)),
            TicketOperationStatus.NotFound => Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Заявка не найдена",
                detail: result.Error),
            TicketOperationStatus.ValidationError => Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Ошибка валидации",
                detail: result.Error),
            TicketOperationStatus.Forbidden => Problem(
                statusCode: StatusCodes.Status403Forbidden,
                title: "Доступ запрещён",
                detail: result.Error),
            _ => Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Конфликт состояния",
                detail: result.Error),
        };
    }

    private long GetCurrentUserId()
    {
        return long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }
}
