using Backend.Data;
using Backend.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

[ApiController]
[Authorize(Roles = "SecurityAdmin")]
[Route("api/users")]
public sealed class UsersController : ControllerBase
{
    private readonly AppDbContext _db;

    public UsersController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<UserOptionResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public ActionResult<IReadOnlyList<UserOptionResponse>> GetAll(
        [FromQuery] string? role)
    {
        if (string.IsNullOrWhiteSpace(role))
        {
            return ValidationProblem(detail: "Параметр role обязателен.");
        }

        var users = _db.Users
            .AsNoTracking()
            .Where(user => user.IsActive && user.Role == role)
            .OrderBy(user => user.Id)
            .ToList()
            .Select(UserOptionResponse.FromUser)
            .ToList();

        return Ok(users);
    }
}
