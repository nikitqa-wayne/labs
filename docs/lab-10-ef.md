# ЛР10. EF Core: сервер пишет в базу

**Статус:** выполнено · **Отчёт:** [reports/lab-10.md](reports/lab-10.md)

> В ЛР11 добавлены JWT и роли; см. [lab-11-auth.md](lab-11-auth.md).

## Цель

Перевести ASP.NET Core с хранения заявок в `List<Ticket>` на PostgreSQL через EF Core. После создания заявки и перезапуска API запись должна оставаться в базе, а JSON и коды ответов ЛР8 — не меняться.

## Стек

- .NET 9 / ASP.NET Core Web API;
- EF Core 9.0.4;
- Npgsql.EntityFrameworkCore.PostgreSQL 9.0.4;
- PostgreSQL 17;
- `dotnet-ef` 9.0.4.

## Что изменилось

| Было в ЛР8 | Стало в ЛР10 |
|------------|--------------|
| `TicketService` хранил `List<Ticket>` | `TicketService` работает с `AppDbContext` |
| `_nextId` в памяти | `id` выдаёт PostgreSQL |
| после перезапуска список пустой | заявки остаются в таблице `access_requests` |
| `AddSingleton<ITicketService>` | `AddScoped<ITicketService>` + `DbContext` на запрос |

Контроллеры, DTO, маршруты и коды ответов не переписывались.

## Файлы

| Файл | Назначение |
|------|------------|
| `backend/Data/AppDbContext.cs` | `DbSet`-наборы, имена таблиц и колонок, связи, ограничения, индексы |
| `backend/Models/User.cs` | Пользователь — автор и исполнитель |
| `backend/Models/NetworkContour.cs` | Справочник сетевых контуров |
| `backend/Models/Ticket.cs` | Заявка; добавлены `CreatedByUserId` и `CancelReason` |
| `backend/Migrations/` | Миграция `InitialCreate` и снимок модели |
| `backend/Services/TicketService.cs` | Чтение и запись через EF Core |
| `backend/Program.cs` | Подключение Npgsql и регистрация `AppDbContext` |
| `backend/appsettings.Development.json.example` | Пример строки подключения без пароля |

## Модель и таблицы

| C# | PostgreSQL | Примечание |
|----|------------|------------|
| `User` | `users` | Автор и исполнитель; `role` — FK на `roles.code` |
| `Role` | `roles` | Справочник ролей (добавлен в ЛР13) |
| `AccessStatus` | `statuses` | Справочник статусов (добавлен в ЛР13) |
| `NetworkContour` | `network_contours` | Справочник контуров |
| `Ticket` | `access_requests` | Главный объект; `status` — FK на `statuses.code` |
| `Ticket.Id` | `access_requests.id` | `bigint`, identity |
| `Ticket.ContourId` | `access_requests.contour_id` | FK → `network_contours.id` |
| `Ticket.CreatedByUserId` | `access_requests.created_by_user_id` | FK → `users.id` |
| `Ticket.AssigneeUserId` | `access_requests.assignee_user_id` | FK → `users.id`, `NULL` допустим |
| `Ticket.CancelReason` | `access_requests.cancel_reason` | обязателен для `Cancelled` |

`AppDbContext.OnModelCreating` задаёт:

- имена таблиц и колонок в `snake_case`;
- справочники `roles` и `statuses` и FK `users.role → roles.code`, `access_requests.status → statuses.code`;
- длины `varchar` и обязательность полей;
- `CHECK` для статуса, длины цели/обоснования, формата номера и причины отмены;
- внешние ключи с `OnDelete(Restrict)`;
- индексы по статусу, контуру, автору, исполнителю и дате;
- `HasData` для 6 пользователей и 3 контуров.

Справочные данные добавляются миграцией, поэтому после `database update` уже есть пользователи 1–6 и контуры `CORP`, `DMZ`, `OT`. Заявок при первом запуске нет.

## Строка подключения

В Git нет настоящего пароля. Используется user-secrets:

```bash
cd backend
dotnet user-secrets set "ConnectionStrings:Default" \
  "Host=localhost;Port=5432;Database=vpn_access_ef;Username=postgres;Password=ВАШ_ПАРОЛЬ"
```

`UserSecretsId` уже задан в `backend.csproj`. В `appsettings.Development.json.example` лежит пример без пароля.

Для проверки можно использовать переменную окружения:

```powershell
$env:ConnectionStrings__Default="Host=localhost;Port=5432;Database=vpn_access_ef;Username=postgres;Password=ВАШ_ПАРОЛЬ"
```

`Program.cs` читает только ключ `ConnectionStrings:Default` и при его отсутствии завершается с понятным сообщением.

## База

Для ЛР10 используется отдельная учебная БД `vpn_access_ef`, чтобы не смешивать ручную схему ЛР9 и миграции EF Core. Не применяйте к ней `db/schema.sql` и `db/seed.sql`: схему и справочники создаёт миграция.

```bash
createdb vpn_access_ef
```

Если база уже есть, создавать её повторно не нужно.

## Миграция

```bash
cd backend
dotnet tool install --global dotnet-ef --version 9.0.4
dotnet ef migrations add InitialCreate
dotnet ef database update
```

В репозитории уже лежит созданная миграция:

```text
backend/Migrations/
├── 20261212092915_InitialCreate.cs
├── 20261212092915_InitialCreate.Designer.cs
└── AppDbContextModelSnapshot.cs
```

Повторный `dotnet ef database update` выводит:

```text
No migrations were applied. The database is already up to date.
```

Позже в репозиторий добавлены миграции `20261212100549_AddPasswordHashes` (ЛР11) и `20261218125010_AddRolesAndStatuses` (ЛР13): справочники `roles`/`statuses` и FK `users.role → roles.code`, `access_requests.status → statuses.code`.

Правила:

- изменили модель — создайте новую миграцию, не редактируйте уже применённую;
- миграции лежат в Git;
- `schema.sql` из ЛР9 остаётся справкой, а не заменой `database update`.

## Сервис

`TicketService` получает `AppDbContext` через конструктор. Список в памяти и счётчик `_nextId` удалены.

| Метод | Что делает |
|-------|------------|
| `GetAll` | `AsNoTracking().OrderBy(Id)` — все заявки из БД |
| `GetById` | `AsNoTracking().FirstOrDefault` — одна заявка или `null` |
| `Create` | создаёт номер, ставит автора и `SaveChanges()` |
| `Assign` | проверяет заявку, статус и пользователя, сохраняет `assignee_user_id` |
| `ChangeStatus` | проверяет переход, сохраняет статус и `updated_at` |

Пока нет авторизации ЛР11, автор новой заявки — пользователь `id = 1` (сотрудник из seed). Это временное правило, а не часть контракта API.

В ЛР8 причина отмены не входила в JSON. Чтобы `CHECK` из ЛР9 не превращал отмену в `500`, при переходе в `Cancelled` без причины сервис записывает «Отменено без указания причины.». В ЛР11 причина будет приходить от пользователя.

### LINQ и SQL

| C# | SQL по смыслу |
|----|----------------|
| `_db.AccessRequests.AsNoTracking().OrderBy(t => t.Id).ToList()` | `SELECT * FROM access_requests ORDER BY id;` |
| `_db.AccessRequests.FirstOrDefault(t => t.Id == id)` | `SELECT * FROM access_requests WHERE id = @id LIMIT 1;` |
| `_db.AccessRequests.Add(ticket); _db.SaveChanges();` | `INSERT INTO access_requests (...) VALUES (...);` |

EF Core формирует параметризованный SQL; вручную SQL в сервисе не пишется.

## Проверка API

| Сценарий | Ожидание | Факт |
|----------|----------|------|
| `GET /api/access-requests` на пустой БД | `200 []` | да |
| `POST` с корректным телом | `201`, запись в БД | `id=1`, `VPN-2026-001` |
| `POST` с короткой целью | `400` | да |
| `POST` с `contourId = 999` | `400` | да |
| `GET /999` | `404` | да |
| `PATCH status` без исполнителя | `409` | да |
| `PATCH assignee` на пользователя 5 | `200` | да |
| `PATCH status` с `X-User-Id: 5` | `200` | да |
| чужой `X-User-Id: 6` | `409` | да |
| `PATCH Cancelled` | `200`, причина записана | да |
| `POST` с занятым номером | `409` | да |
| `DELETE` | `405` | да |

## Рестарт-тест

1. Создана заявка `id = 2`, `VPN-2026-002`, статус `New`, исполнитель `5`.
2. API остановлен.
3. API запущен снова.
4. `GET /api/access-requests/2` вернул `200` и те же поля.
5. `SELECT` в PostgreSQL показал ту же строку.

Подробности и скриншоты — в [отчёте](reports/lab-10.md).

## Ограничения

- Автор заявки пока фиксирован (`id = 1`), потому что авторизация — ЛР11.
- Причина отмены подставляется сервером, если клиент её не передал.
- Клиент Vue продолжает работать с mock; реальное подключение — ЛР12.
- Схема создаётся миграцией EF Core; `db/schema.sql` остаётся учебным SQL из ЛР9.
- В Git нет пароля и настоящей строки подключения.

## Итоговая проверка

- [x] EF Core и Npgsql подключены
- [x] `AppDbContext` описывает пять таблиц, включая справочники `roles` и `statuses`
- [x] Модель соответствует схеме ЛР9
- [x] Миграция лежит в Git
- [x] `database update` создаёт таблицы
- [x] POST, оба GET и оба PATCH работают
- [x] Заявка сохраняется после перезапуска API
- [x] `404` и `409` не изменились
- [x] Строка подключения не лежит в Git
