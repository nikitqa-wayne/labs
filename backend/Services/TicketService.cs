namespace Backend.Services;

public sealed class TicketService : ITicketService
{
    public string GetStorageDescription()
    {
        return "in-memory (ЛР7; после перезапуска данные пропадут)";
    }
}
