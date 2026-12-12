using Backend.Dtos;
using Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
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
        var items = _tickets.GetAll()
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

        return Ok(AccessRequestResponse.FromTicket(ticket));
    }

    [HttpPost]
    [ProducesResponseType(typeof(AccessRequestResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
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
            request.Justification?.Trim() ?? string.Empty);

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
    [ProducesResponseType(typeof(AccessRequestResponse), StatusCodes.Status200OK)]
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
    [ProducesResponseType(typeof(AccessRequestResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public ActionResult<AccessRequestResponse> ChangeStatus(
        long id,
        [FromBody] ChangeStatusRequest request,
        [FromHeader(Name = "X-User-Id")] long? currentUserId)
    {
        var result = _tickets.ChangeStatus(
            id,
            request.Status,
            currentUserId);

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
}
