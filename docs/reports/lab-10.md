# Отчёт по лабораторной работе № 10

| Поле | Значение |
|------|----------|
| Дисциплина | Б1.В.ДЭ.01.02.02 · РИС и Web · КГЭУ |
| Студент | Карпухин Никита Дмитриевич |
| Группа | ТРИС-3-23 |
| Дата | 12.12.2026 |
| № ЛР | 10 |
| Тема работы | EF Core: сервер пишет в базу |
| Тема проекта | Система управления заявками на предоставление удалённого доступа (VPN) |

---

## 1. Цель

Заменить хранение заявок в `List<Ticket>` на PostgreSQL через EF Core. После создания заявки и перезапуска API запись должна оставаться в базе; JSON и коды ответов ЛР8 не меняются.

## 2. Что сделали

1. Подключили пакеты `Microsoft.EntityFrameworkCore.Design` и `Npgsql.EntityFrameworkCore.PostgreSQL` версии 9.0.4.
2. Создали сущности `User`, `NetworkContour` и расширили `Ticket` полями `CreatedByUserId` и `CancelReason`.
3. Добавили `AppDbContext` с таблицами `users`, `network_contours`, `access_requests`.
4. Настроили имена колонок, длины, `CHECK`, внешние ключи и индексы по схеме ЛР9.
5. Добавили справочные данные через `HasData`: 6 пользователей и 3 контура.
6. Создали миграцию `InitialCreate` и применили её к БД `vpn_access_ef`.
7. Переписали `TicketService` на `AppDbContext`; список в памяти и `_nextId` удалены.
8. Зарегистрировали `DbContext` и `ITicketService` как scoped-сервисы.
9. Проверили POST, оба GET, оба PATCH, `400`, `404`, `409` и `405`.
10. Выполнили рестарт-тест: заявка `id = 2` осталась в PostgreSQL после остановки и запуска API.

## 3. Пакеты и версии

| Компонент | Версия |
|-----------|--------|
| .NET | 9.0.314 |
| EF Core | 9.0.4 |
| Npgsql.EntityFrameworkCore.PostgreSQL | 9.0.4 |
| dotnet-ef | 9.0.4 |
| PostgreSQL | 17.6 |

Миграция:

```text
20261212092915_InitialCreate
ProductVersion: 9.0.4
```

## 4. Модель и база

| C# | Таблица PostgreSQL | Ключи и связи |
|----|--------------------|---------------|
| `User` | `users` | `PK id`, `UQ login` |
| `NetworkContour` | `network_contours` | `PK id`, `UQ code` |
| `Ticket` | `access_requests` | `PK id`, `UQ request_number`, три `FK` |

Связи:

- `Ticket.ContourId → network_contours.id` — обязательная;
- `Ticket.CreatedByUserId → users.id` — обязательная;
- `Ticket.AssigneeUserId → users.id` — необязательная, допускает `NULL`.

Позже, в ЛР13, добавлены справочники `roles` и `statuses` и FK `users.role → roles.code`, `access_requests.status → statuses.code` (миграция `AddRolesAndStatuses`). Основные сущности и связи не изменились.

В миграции сохранены ограничения ЛР9:

```sql
CHECK (status IN ('New', 'InProgress', 'Closed', 'Cancelled'))
```

```sql
CHECK (
    status <> 'Cancelled'
    OR (
        cancel_reason IS NOT NULL
        AND char_length(btrim(cancel_reason)) BETWEEN 5 AND 300
    )
)
```

Имена таблиц и колонок заданы явно в `AppDbContext`, поэтому EF Core не создал `Tickets`, `ContourId` или `CreatedAt` в camelCase.

### Справочные данные

Миграция добавляет:

- 6 пользователей: сотрудники, администраторы ИБ и начальник отдела;
- 3 контура: `CORP`, `DMZ`, `OT`.

Пользователь `id = 1` используется как временный автор новой заявки до ЛР11. Пользователь `id = 5` нужен для проверки назначения, `id = 6` — для проверки чужого исполнителя.

## 5. DbContext и сервис

`AppDbContext` содержит:

```csharp
public DbSet<Ticket> AccessRequests => Set<Ticket>();
public DbSet<User> Users => Set<User>();
public DbSet<NetworkContour> NetworkContours => Set<NetworkContour>();
```

`TicketService` получает контекст через конструктор. Вместо списка:

| Метод | Работа с БД |
|-------|-------------|
| `GetAll` | `AsNoTracking().OrderBy(Id).ToList()` |
| `GetById` | `AsNoTracking().FirstOrDefault(...)` |
| `Create` | `Add` + `SaveChanges`, `id` выдаёт PostgreSQL |
| `Assign` | изменение `assignee_user_id` + `SaveChanges` |
| `ChangeStatus` | изменение `status` + `SaveChanges` |

Пара «LINQ / SQL»:

```csharp
_db.AccessRequests
    .AsNoTracking()
    .OrderBy(ticket => ticket.Id)
    .ToList();
```

```sql
SELECT *
FROM access_requests
ORDER BY id;
```

`TicketService` зарегистрирован как `AddScoped`, потому что `AppDbContext` живёт в пределах HTTP-запроса.

## 6. Подключение и миграция

Строка подключения хранится в user-secrets:

```bash
cd backend
dotnet user-secrets set "ConnectionStrings:Default" \
  "Host=localhost;Port=5432;Database=vpn_access_ef;Username=postgres;Password=ВАШ_ПАРОЛЬ"
```

В Git её нет. В `backend/appsettings.Development.json.example` — пример без пароля.

Для ЛР10 используется отдельная БД `vpn_access_ef`; `db/schema.sql` и `db/seed.sql` к ней не применяются, потому что схему и справочники создаёт миграция.

Создание базы и применение миграции:

```bash
createdb vpn_access_ef
cd backend
dotnet tool install --global dotnet-ef --version 9.0.4
dotnet ef database update
```

Повторный запуск `database update`:

```text
No migrations were applied. The database is already up to date.
```

После всех миграций текущего репозитория в `vpn_access_ef` есть:

- `roles` — 3 строки;
- `statuses` — 4 строки;
- `users` — 6 строк;
- `network_contours` — 3 строки;
- `access_requests` — 0 строк;
- `__EFMigrationsHistory` — 3 строки (`InitialCreate`, `AddPasswordHashes`, `AddRolesAndStatuses`).

![Миграция и таблицы](img/lab-10-migration.png)

## 7. Проверка API

| Сценарий | Ответ | Что проверено |
|----------|-------|---------------|
| `GET /api/access-requests` на пустой БД | `200 []` | Чтение из пустой таблицы |
| `POST` с корректным телом | `201`, `id=1`, `VPN-2026-001` | INSERT и identity |
| Короткая цель `abc` | `400` | DTO-валидация |
| `contourId = 999` | `400` | Контура нет в справочнике |
| `GET /999` | `404` | Нет строки |
| `PATCH status` без исполнителя | `409` | «Сначала назначьте исполнителя» |
| `PATCH assignee` на пользователя 5 | `200` | UPDATE `assignee_user_id` |
| `PATCH InProgress` с `X-User-Id: 5` | `200` | UPDATE `status` |
| `PATCH Closed` с `X-User-Id: 5` | `200` | Переход сохранён |
| `PATCH InProgress` с `X-User-Id: 6` | `409` | Чужой исполнитель |
| `PATCH Cancelled` | `200` | `cancel_reason` записан |
| `POST` с уже занятым номером | `409` | «Заявка с таким номером уже существует» |
| `DELETE` | `405` | Удаления нет |

Создание:

```json
{
  "id": 1,
  "requestNumber": "VPN-2026-001",
  "purpose": "Доступ к корпоративному контуру для проверки EF Core",
  "contourId": 1,
  "justification": "Нужен доступ для проверки сохранения заявки после перезапуска API.",
  "status": "New",
  "assigneeUserId": null
}
```

Чужой исполнитель:

```json
{
  "title": "Конфликт состояния",
  "status": 409,
  "detail": "Менять статус может только назначенный исполнитель."
}
```

После отмены заявки `id = 3` в БД:

```text
 id | request_number |  status   | assignee_user_id |         cancel_reason
----+----------------+-----------+------------------+--------------------------------
  3 | VPN-2026-003   | Cancelled |                  | Отменено без указания причины.
```

Причина подставлена сервисом: в JSON ЛР8 поля `cancelReason` нет, а `CHECK` ЛР9 требует причину для статуса `Cancelled`.

## 8. Рестарт-тест

До остановки API была создана заявка:

| Поле | Значение |
|------|----------|
| `id` | `2` |
| `requestNumber` | `VPN-2026-002` |
| `purpose` | `Заявка для проверки рестарта API` |
| `status` | `New` |
| `assigneeUserId` | `5` |

Действия:

1. API остановлен.
2. API запущен снова.
3. Выполнен `GET /api/access-requests/2`.

Ответ после перезапуска: `200`, тот же `id = 2`, тот же номер, цель, статус и исполнитель.

```json
{
  "id": 2,
  "requestNumber": "VPN-2026-002",
  "purpose": "Заявка для проверки рестарта API",
  "contourId": 2,
  "status": "New",
  "assigneeUserId": 5
}
```

Проверка в PostgreSQL:

```sql
SELECT id, request_number, purpose, status, assignee_user_id
FROM access_requests
WHERE id = 2;
```

```text
 id | request_number |               purpose            | status | assignee_user_id
----+----------------+----------------------------------+--------+------------------
  2 | VPN-2026-002   | Заявка для проверки рестарта API | New    |                5
(1 row)
```

![Заявка id = 2 после перезапуска API](img/lab-10-restart.png)

После теста в таблице три заявки:

| `id` | `request_number` | `status` | `assignee_user_id` |
|------|------------------|----------|--------------------|
| 1 | `VPN-2026-001` | `Closed` | 5 |
| 2 | `VPN-2026-002` | `New` | 5 |
| 3 | `VPN-2026-003` | `Cancelled` | `NULL` |

## 9. `/info` и Swagger

`GET /info`:

```json
{
  "application": "VPN Access Requests API",
  "environment": "Development",
  "version": "ЛР10",
  "storage": "PostgreSQL via EF Core (ЛР10)"
}
```

![Ответ /info](img/lab-10-info.png)

Swagger показывает версию `ЛР10` и те же пять маршрутов API:

![Swagger ЛР10](img/lab-10-swagger.png)

## 10. Секреты и Git

- Настоящий пароль PostgreSQL в репозиторий не добавлен.
- `appsettings.Development.json.example` содержит строку подключения без пароля.
- `Migrations/` лежит в Git.
- Локальные `.dotnet-tools/`, `.nuget-packages/`, `bin/` и `obj/` не отслеживаются.
- В учебных данных используются заглушки вместо настоящих хешей паролей.

## 11. Ограничения

- Автор заявки пока фиксирован: `CreatedByUserId = 1`. Это заменит авторизация ЛР11.
- Причина отмены подставляется сервером, если клиент её не передал.
- Vue по-прежнему работает с mock; реальное подключение — ЛР12.
- Схема создаётся миграцией EF Core; `db/schema.sql` остаётся учебной SQL-схемой ЛР9.

## 12. Что осталось на следующую работу

1. **ЛР11:** вход, роли и отказ `403` вместо временного `X-User-Id`.
2. **ЛР12:** отключить mock во Vue и подключить клиент к реальному API.

---

Подпись студента: __________ дата: __________
