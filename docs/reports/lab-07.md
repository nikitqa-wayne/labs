# Отчёт по лабораторной работе № 7

| Поле | Значение |
|------|----------|
| Дисциплина | Б1.В.ДЭ.01.02.02 · РИС и Web · КГЭУ |
| Студент | Карпухин Никита Дмитриевич |
| Группа | ТРИС-3-23 |
| Дата | 11.12.2026 |
| № ЛР | 7 |
| Тема работы | ASP.NET Core: каркас Web API |
| Тема проекта | Система управления заявками на предоставление удалённого доступа (VPN) |

---

## 1. Цель

Поднять в том же репозитории сервер ASP.NET Core на порту `5000`, открыть Swagger и добавить служебные `/health` и `/info`. Создание заявок на этой работе не реализуется — это ЛР8.

## 2. Что сделали

1. Создали проект `backend/` на ASP.NET Core Web API с контроллерами.
2. Зафиксировали HTTP-порт `5000` в `Properties/launchSettings.json`.
3. Подключили Swagger в Development: `AddSwaggerGen`, `UseSwagger`, `UseSwaggerUI`.
4. Добавили `GET /health`, который возвращает `200` и `ok`.
5. Добавили `GET /info` с именем приложения, средой, версией и типом хранения.
6. Создали слои `Controllers`, `Services`, `Models`, `Data`.
7. Зарегистрировали `ITicketService` в DI через `AddSingleton`.
8. `InfoController` получает сервис через конструктор, а не создаёт через `new`.
9. Добавили контроллер-заготовку `TicketsController`: `GET /api/access-requests` отвечает `501`, а не мнимым списком.
10. Исключили `bin/` и `obj/` из Git.

## 3. Запуск

```bash
cd backend
dotnet restore
dotnet run
```

Проверка окружения и сборки:

```text
dotnet --version  → 9.0.314
dotnet build      → 0 предупреждений, 0 ошибок
dotnet run        → Now listening on: http://localhost:5000
                    Hosting environment: Development
```

## 4. Адреса и результаты

| Адрес | HTTP | Содержимое |
|-------|------|------------|
| `http://localhost:5000/swagger` | `200` | Swagger UI |
| `http://localhost:5000/health` | `200` | `ok` |
| `http://localhost:5000/info` | `200` | JSON с приложением, средой, версией и хранением |
| `http://localhost:5000/api/access-requests` | `501` | Заготовка, список появится в ЛР8 |

### Swagger

![Swagger UI](img/lab-07-swagger.png)

На странице видны `/health`, `/info` и заготовка `/api/access-requests`.

### `/health`

```http
GET http://localhost:5000/health

200 OK
ok
```

![Ответ /health](img/lab-07-health.png)

### `/info`

```json
{
  "application": "VPN Access Requests API",
  "environment": "Development",
  "version": "ЛР7",
  "storage": "in-memory (ЛР7; после перезапуска данные пропадут)"
}
```

![Ответ /info](img/lab-07-info.png)

## 5. `/health` ≠ создание заявки

| Утверждение | Да/нет |
|-------------|--------|
| `/health` возвращает `200` без тела заявки | да |
| `/health` не принимает `purpose`, `contourId`, `justification` | да |
| `POST /health` отвечает `405`, а не создаёт заявку | да |
| Успешный `/health` не доказывает работу `POST /api/access-requests` | да |
| Создание главного объекта относится к ЛР8 | да |
| README прямо объясняет это различие | да |
| Swagger и `/health` проверены отдельно | да |

`/health` — это проверка liveness: процесс запущен и отвечает. Она не доказывает, что создание заявки реализовано.

## 6. Слои и DI

`ITicketService` зарегистрирован в `Program.cs`:

```csharp
builder.Services.AddSingleton<ITicketService, TicketService>();
```

`InfoController` получает его через конструктор:

```csharp
public InfoController(IHostEnvironment environment, ITicketService tickets)
```

Сервис зарегистрирован через DI, чтобы контроллер не создавал реализацию через `new`. Позже вместо заготовки можно подставить работу с PostgreSQL, не переписывая контроллер.

## 7. Ограничения

- Нет CRUD заявок: `GET /api/access-requests` отвечает `501`.
- Нет подключения Vue к серверу и настройки CORS.
- Нет базы данных.
- Данные заявок пока не хранятся; после перезапуска сервер стартует заново.
- `bin/` и `obj/` не отслеживаются Git.

## 8. Что осталось на следующую работу

1. **ЛР8:** `GET`/`POST` заявок, валидация, ответы `201`/`400`.
2. **ЛР9–ЛР10:** PostgreSQL, SQL, EF Core.
3. **ЛР11:** вход и роли.
4. **ЛР12:** отключить mock во Vue и подключить клиент к реальному API.

---

Подпись студента: __________ дата: __________
