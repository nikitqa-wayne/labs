using Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("info")]
public sealed class InfoController : ControllerBase
{
    private readonly IHostEnvironment _environment;
    private readonly ITicketService _tickets;

    public InfoController(IHostEnvironment environment, ITicketService tickets)
    {
        _environment = environment;
        _tickets = tickets;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            application = "VPN Access Requests API",
            environment = _environment.EnvironmentName,
            version = "ЛР10",
            storage = _tickets.GetStorageDescription(),
        });
    }
}
