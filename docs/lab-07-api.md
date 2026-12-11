# ЛР7. ASP.NET Core: каркас Web API

**Статус:** выполнено · **Отчёт:** [reports/lab-07.md](reports/lab-07.md)

## Цель

Поднять в том же репозитории серверную часть на ASP.NET Core, зафиксировать порт `5000`, открыть Swagger и добавить служебные адреса `/health` и `/info`. Создание заявок в ЛР7 ещё не реализуется — это ЛР8.

## Стек

- C# и .NET 9 (подойдёт .NET 8 или новее);
- ASP.NET Core Web API с контроллерами;
- Swashbuckle.AspNetCore — Swagger UI;
- порт `http://localhost:5000`.

## Файлы

```text
backend/
├── backend.csproj
├── Program.cs
├── appsettings.json
├── appsettings.Development.json
├── backend.http
├── Properties/
│   └── launchSettings.json     # HTTP-порт 5000
├── Controllers/
│   ├── InfoController.cs       # GET /info, DI через конструктор
│   └── TicketsController.cs    # заготовка GET /api/access-requests → 501
├── Services/
│   ├── ITicketService.cs
│   └── TicketService.cs        # сервис-заготовка, зарегистрирован в DI
├── Models/
│   └── Ticket.cs               # модель-заготовка по ЛР2
└── Data/
    └── .gitkeep                # здесь появится доступ к данным
```

## Слои и DI

- **Controller** принимает HTTP-запрос и формирует ответ.
- **Service** содержит правила; сегодня — заготовка.
- **Model** описывает заявку.
- **Data** пока пуста; PostgreSQL и EF Core появятся в ЛР9–ЛР10.

`ITicketService` регистрируется в `Program.cs` как singleton:

```csharp
builder.Services.AddSingleton<ITicketService, TicketService>();
```

`InfoController` получает сервис через конструктор, а не создаёт через `new`. Поэтому реализацию хранения можно заменить, не переписывая контроллер.

## Адреса

| Адрес | Ответ |
|-------|-------|
| `http://localhost:5000/swagger` | Swagger UI в Development |
| `http://localhost:5000/health` | `200` и текст `ok` |
| `http://localhost:5000/info` | JSON: имя приложения, среда, версия, тип хранения |
| `http://localhost:5000/api/access-requests` | `501 Not Implemented` — заготовка на ЛР8 |

## `/health` — не создание заявки

`GET /health` проверяет только **liveness**: процесс запущен и отвечает на HTTP. Он не принимает `purpose`, `contourId` или `justification`, не создаёт запись и не доказывает, что `POST /api/access-requests` готов.

Создание заявки относится к ЛР8. В ЛР7 данных заявок в памяти ещё нет; после перезапуска сервер стартует заново.

## Swagger

В Development подключены:

```csharp
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
```

Swagger показывает `/health`, `/info` и заготовку `/api/access-requests`. Среда `Development` задана в `Properties/launchSettings.json`.

## Запуск

```bash
cd backend
dotnet restore
dotnet run
```

Сервер слушает `http://localhost:5000`. Остановка — `Ctrl+C`, повторный запуск — снова `dotnet run`.

`bin/` и `obj/` исключены из Git: это генерируемые артефакты сборки.

## Ограничения ЛР7

- нет CRUD заявок;
- нет подключения Vue к серверу и настройки CORS;
- нет базы данных;
- `/api/access-requests` отвечает `501`, а не мнимый список.

Это сознательная граница: сначала рабочий каркас и Swagger, затем операции с заявками в ЛР8.
