using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("api/access-requests")]
public sealed class TicketsController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return StatusCode(StatusCodes.Status501NotImplemented, new
        {
            message = "Список заявок появится в ЛР8.",
            lab = "ЛР7",
        });
    }
}
