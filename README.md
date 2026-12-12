# Лабораторные работы по курсу «РИС и Web»

## Информация о студенте

- **ФИО:** Карпухин Никита Дмитриевич
- **Группа:** ТРИС-3-23
- **Дисциплина:** Б1.В.ДЭ.01.02.02 · РИС и Web · КГЭУ
- **Тема:** Система управления заявками на предоставление удалённого доступа (VPN)
- **Статус темы:** ждём утверждения

## Технологический стек

| Слой | Технология | Порт в разработке |
|------|------------|-------------------|
| Клиент | Vue 3 + Vite + Vue Router, JavaScript | `5173` |
| Сервер | ASP.NET Core Web API, .NET 9 | `5000` |
| ORM | EF Core 9 + Npgsql 9.0.4 | — |
| База данных | PostgreSQL 17 | `5432` |

## Описание проекта

Информационная система для автоматизации процесса подачи сотрудниками заявок на получение прав удалённого доступа к корпоративной сети (VPN). Система обеспечивает контроль со стороны службы информационной безопасности и учёт выданных доступов.

Главный объект — **заявка на доступ** (`AccessRequest`). Справочник — **сетевой контур** (`NetworkContour`). Участники — **сотрудник**, **администратор ИБ** и **начальник отдела ИБ**.

## Статус лабораторных

| ЛР | Тема | Что сдано | Статус |
|----|------|-----------|--------|
| ЛР1 | Анализ, требования и выбор темы | Заявка на тему, техническое задание, три критерия | Готово |
| ЛР2 | Архитектура и модель данных | Схема из трёх узлов, ER-модель, контракт API, матрица требований | Готово |
| ЛР3 | Vue 3: каркас и три экрана | Клиент в `frontend/`: список, создание, вход | Готово |
| ЛР4 | Vue: компоненты и маршруты | `vue-router`, страницы, `AppHeader`, `TicketTable`, общий store | Готово |
| ЛР5 | Vue: форма и список в памяти | Валидация формы, добавление заявки, F5-сброс | Готово |
| ЛР6 | Vue: клиент API и mock | `getTickets` / `createTicket`, четыре состояния списка, 400/500/нет связи | Готово |
| ЛР7 | ASP.NET Core: каркас Web API | `backend/`, порт `5000`, Swagger, `/health`, `/info`, DI | Готово |
| ЛР8 | REST: заявки и валидация | `POST`/`GET`/два `PATCH`, `201`/`400`/`404`/`409`, Postman-коллекция | Готово |
| ЛР9 | PostgreSQL и SQL | `db/schema.sql`, `seed.sql`, `queries.sql`, индексы, `JOIN` и `GROUP BY` | Готово |
| ЛР10 | EF Core: сервер пишет в базу | `AppDbContext`, миграция `InitialCreate`, PostgreSQL, рестарт-тест | Готово |
| ЛР11+ | Вход и интеграция клиента | Появятся в следующих работах | В плане |

## Структура репозитория

```text
.
|-- README.md
|-- .gitignore
|-- db/
|   |-- schema.sql                 # ЛР9: таблицы, ключи, CHECK, индексы
|   |-- seed.sql                   # ЛР9: 4 пользователя, 3 контура, 7 заявок
|   `-- queries.sql                # ЛР9: фильтр, JOIN, GROUP BY, проверка CHECK
|-- docs/
|   |-- project-proposal.md        # ЛР1: заявка на тему
|   |-- lab-01-requirements.md     # ЛР1: ТЗ и три критерия
|   |-- architecture.md            # ЛР2: три узла и две связи
|   |-- data-model.md              # ЛР2: ER-модель, ключи, 3НФ, статусы
|   |-- api-contract.md            # ЛР2: HTTP-контракт Vue ↔ ASP.NET Core
|   |-- requirements-matrix.md     # ЛР2: требование → поле → запрос → проверка
|   |-- lab-03-vue.md              # ЛР3: каркас и три экрана
|   |-- lab-04-router.md           # ЛР4: компоненты и маршруты
|   |-- lab-05-form.md             # ЛР5: форма и список в памяти
|   |-- lab-06-api.md              # ЛР6: API-модуль, mock, состояния
|   |-- lab-07-api.md              # ЛР7: каркас ASP.NET Core Web API
|   |-- lab-08-api.md              # ЛР8: REST заявок и валидация
|   |-- lab-09-db.md               # ЛР9: схема PostgreSQL и SQL-запросы
|   |-- lab-10-ef.md               # ЛР10: EF Core и миграции
|   |-- api-collection/
|   |   `-- access-requests.postman_collection.json
|   `-- reports/
|       |-- lab-02.md … lab-10.md
|       `-- img/
|-- frontend/
|   |-- .env.example               # в Git; .env — локально и не в Git
|   |-- package.json
|   |-- package-lock.json
|   |-- index.html
|   |-- vite.config.js
|   |-- public/
|   |   `-- favicon.svg
|   `-- src/
|       |-- main.js
|       |-- App.vue
|       |-- router.js
|       |-- ticketsStore.js
|       |-- api/
|       |   |-- tickets.js
|       |   `-- mockTickets.js
|       |-- assets/
|       |   `-- main.css
|       |-- components/
|       |   |-- AppHeader.vue
|       |   `-- TicketTable.vue
|       `-- pages/
|           |-- TicketList.vue
|           |-- TicketNew.vue
|           `-- Login.vue
`-- backend/
    |-- backend.csproj              # EF Core, Npgsql, UserSecretsId
    |-- Program.cs                  # DbContext, Npgsql, scoped-сервис
    |-- appsettings.json
    |-- appsettings.Development.json
    |-- appsettings.Development.json.example  # пример без пароля
    |-- backend.http
    |-- Properties/
    |   `-- launchSettings.json     # HTTP-порт 5000
    |-- Controllers/
    |   |-- InfoController.cs
    |   `-- TicketsController.cs
    |-- Dtos/
    |   |-- CreateAccessRequestRequest.cs
    |   |-- AssignAccessRequestRequest.cs
    |   |-- ChangeStatusRequest.cs
    |   `-- AccessRequestResponse.cs
    |-- Services/
    |   |-- ITicketService.cs
    |   |-- TicketService.cs        # работа через AppDbContext
    |   `-- TicketOperationResult.cs
    |-- Models/
    |   |-- Ticket.cs
    |   |-- User.cs
    |   `-- NetworkContour.cs
    |-- Migrations/
    |   |-- 20261212092915_InitialCreate.cs
    |   |-- 20261212092915_InitialCreate.Designer.cs
    |   `-- AppDbContextModelSnapshot.cs
    `-- Data/
        `-- AppDbContext.cs
```

## Запуск клиента

Нужен Node.js LTS.

```powershell
cd frontend
Copy-Item .env.example .env
npm install
npm run dev
```

В bash вместо `Copy-Item`:

```bash
cp .env.example .env
```

Открыть адрес, который напечатает Vite, обычно `http://localhost:5173`.

`.env` хранится локально и не коммитится. В Git есть только `.env.example` без секретов.

## Запуск API

Нужны .NET SDK 9 и PostgreSQL 17.

```bash
createdb vpn_access_ef
cd backend
dotnet tool install --global dotnet-ef --version 9.0.4
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=vpn_access_ef;Username=postgres;Password=ВАШ_ПАРОЛЬ"
dotnet restore
dotnet ef database update
dotnet run
```

Строка подключения хранится в user-secrets и не попадает в Git. В `backend/appsettings.Development.json.example` есть пример без пароля.

Сервер слушает `http://localhost:5000`.

| Адрес | Что открывается |
|-------|-----------------|
| `http://localhost:5000/swagger` | Swagger UI в Development |
| `http://localhost:5000/health` | `200` и `ok` |
| `http://localhost:5000/info` | имя приложения, среда, версия, тип хранения |

**REST API читает и пишет PostgreSQL через EF Core.** После перезапуска сервера заявки остаются в базе. Миграция `backend/Migrations/20261212092915_InitialCreate.cs` создаёт таблицы; `database update` повторно ничего не меняет.

**`/health` проверяет только доступность процесса (liveness), а не создание заявки.** Успешный `200` на `/health` не доказывает, что `POST /api/access-requests` уже готов; создание проверяется отдельным запросом.

## API заявок (ЛР8–ЛР10)

| Метод и путь | Успех | Назначение |
|--------------|-------|------------|
| `POST /api/access-requests` | `201` | Создать заявку |
| `GET /api/access-requests` | `200` | Список; пустой — `200 []` |
| `GET /api/access-requests/{id}` | `200` | Одна заявка |
| `PATCH /api/access-requests/{id}/assignee` | `200` | Назначить исполнителя |
| `PATCH /api/access-requests/{id}/status` | `200` | Сменить статус |

`DELETE` нет. Общего `PATCH` «обновить всё» нет: назначение и статус разделены.

| Код | Когда |
|-----|-------|
| `200` | Чтение, назначение, смена статуса |
| `201` | Создание; в ответе `id`, `requestNumber`, `status: New` |
| `400` | Ошибка полей или неизвестный статус |
| `404` | Нет заявки с таким `id` |
| `409` | Действие противоречит состоянию процесса |
| `405` | Например, `DELETE` |
| `500` | Неожиданный сбой; клиенту безопасный ProblemDetails |

Правила процесса: `New → InProgress` требует исполнителя; `InProgress → Closed` — только назначенный; отменить новую можно без исполнителя; `InProgress → Cancelled` — только назначенный. Повторная установка того же статуса и переходы из `Closed`/`Cancelled` — `409`.

Текущий пользователь пока передаётся заголовком `X-User-Id`. Если заголовок указан и не совпадает с `assigneeUserId`, смена статуса даёт `409`. Без заголовка проверка личности откладывается до ЛР11.

Автор новой заявки пока фиксирован: `created_by_user_id = 1`. Причина отмены, если клиент её не передал, заполняется сервером, чтобы `CHECK` ЛР9 не давал `500`. Оба правила временные и относятся к ЛР10.

Для проверки безопасного `500` в Development можно отправить `X-Test-Crash: 1` при создании: сервер пишет одну строку в лог, клиент получает ProblemDetails без stack trace. В обычных запросах заголовок не используется.

### Коллекция запросов

`docs/api-collection/access-requests.postman_collection.json` — 8 запросов: создание `201`, статус без исполнителя `409`, назначение и два перехода, короткая цель `400`, несуществующий `id` `404`, список `200`.

Импортировать в Postman; переменная `baseUrl = http://localhost:5000`. После создания коллекция сохраняет `ticketId`.

## База данных (ЛР9)

SQL-схема лежит в `db/` и не зависит от backend: её можно выполнить в `psql` или pgAdmin.

| Файл | Что делает |
|------|------------|
| `db/schema.sql` | Создаёт `users`, `network_contours`, `access_requests`, ключи, `CHECK` и индексы |
| `db/seed.sql` | Заполняет 4 пользователя, 3 контура и 7 заявок во всех четырёх статусах |
| `db/queries.sql` | Фильтр, сортировка, `JOIN`, `GROUP BY` и проверка `CHECK` |

```bash
createdb vpn_access
psql -d vpn_access -f db/schema.sql
psql -d vpn_access -f db/seed.sql
psql -d vpn_access -f db/queries.sql
```

Схему и seed можно запускать повторно: `schema.sql` пересоздаёт только три таблицы проекта, `seed.sql` очищает их через `TRUNCATE` и заполняет заново.

| Правило | Где закреплено |
|---------|----------------|
| Только четыре статуса | `CHECK (status IN ('New', 'InProgress', 'Closed', 'Cancelled'))` |
| Отмена требует причину | `CHECK` на `cancel_reason` длиной 5–300 |
| Новая заявка может быть без исполнителя | `assignee_user_id` допускает `NULL` |
| Название контура не дублируется | В заявке только `contour_id`, название — в `network_contours.name` |
| Быстрый фильтр по статусу | `ix_access_requests_status` |
| Быстрый `JOIN` по контуру | `ix_access_requests_contour` |

Проверено на PostgreSQL 17.6: после перезапуска PostgreSQL в таблице `vpn_access` остаются 7 заявок. Пароль PostgreSQL задаётся при установке и в репозиторий не попадает; в seed лежат только учебные заглушки вместо настоящих хешей.

## EF Core (ЛР10)

Для ЛР10 используется отдельная БД `vpn_access_ef`: ручная SQL-схема ЛР9 остаётся справкой, а таблицы для API создаёт миграция EF Core. Не запускайте `db/schema.sql` и `db/seed.sql` в `vpn_access_ef`: для неё источник схемы — миграция.

| Компонент | Версия |
|-----------|--------|
| EF Core | 9.0.4 |
| Npgsql.EntityFrameworkCore.PostgreSQL | 9.0.4 |
| dotnet-ef | 9.0.4 |

| Класс | Таблица |
|-------|---------|
| `Ticket` | `access_requests` |
| `User` | `users` |
| `NetworkContour` | `network_contours` |

`AppDbContext` задаёт `snake_case`-имена, длины, `CHECK`, внешние ключи и индексы. Миграция также добавляет 6 пользователей и 3 контура; заявок при первом запуске нет.

```bash
cd backend
dotnet ef migrations add InitialCreate   # уже создана и лежит в Git
dotnet ef database update
```

Проверенный рестарт-тест: заявка `id = 2` (`VPN-2026-002`, статус `New`, исполнитель `5`) создана через API, API остановлен и запущен снова, `GET /api/access-requests/2` вернул те же поля. Повторный `database update` вывел `No migrations were applied`.

Пока нет авторизации ЛР11, автор новой заявки — пользователь `id = 1`. Причина отмены, если клиент её не передал, заполняется сервером, чтобы `CHECK` ЛР9 не давал `500`.

## Слои backend

| Папка | Назначение |
|-------|------------|
| `Controllers/` | HTTP-контроллеры: `/info`, `/api/access-requests` |
| `Dtos/` | входные и выходные DTO API |
| `Services/` | правила процесса и запись через `AppDbContext` |
| `Models/` | `Ticket`, `User`, `NetworkContour` |
| `Data/` | `AppDbContext` и настройка таблиц |
| `Migrations/` | `InitialCreate` и снимок модели |

`ITicketService` зарегистрирован в `Program.cs` через `AddScoped`, потому что `AppDbContext` живёт в пределах HTTP-запроса. Контроллер получает сервис через конструктор, а не создаёт через `new`. DTO не содержат `id`, `requestNumber` и `status` при создании — их задаёт сервер.

## Маршруты клиента

| Адрес | Компонент | Что видно |
|-------|-----------|-----------|
| `http://localhost:5173/` | `pages/TicketList.vue` | Список: загрузка / пусто / данные / ошибка |
| `http://localhost:5173/new` | `pages/TicketNew.vue` | Форма создания с проверкой и отправкой |
| `http://localhost:5173/login` | `pages/Login.vue` | Логин, пароль и кнопка входа |

Клиент пока работает с mock; отключение mock и подключение к реальному API — ЛР12.

## Документы по лабораторным

| ЛР | Документы и отчёт | Что внутри |
|----|-------------------|------------|
| ЛР1 | [project-proposal.md](docs/project-proposal.md), [lab-01-requirements.md](docs/lab-01-requirements.md) | Тема, заказчик, роли, требования, три критерия |
| ЛР2 | [architecture.md](docs/architecture.md), [data-model.md](docs/data-model.md), [api-contract.md](docs/api-contract.md), [requirements-matrix.md](docs/requirements-matrix.md) | Три узла, ER-модель, 3НФ, HTTP-контракт, матрица |
| ЛР3 | [lab-03-vue.md](docs/lab-03-vue.md), [отчёт](docs/reports/lab-03.md) | Каркас Vue 3, три экрана, поля из ЛР2 |
| ЛР4 | [lab-04-router.md](docs/lab-04-router.md), [отчёт](docs/reports/lab-04.md) | Маршруты, компоненты, props, общий store |
| ЛР5 | [lab-05-form.md](docs/lab-05-form.md), [отчёт](docs/reports/lab-05.md) | Валидация, добавление в память, успех/отказ/F5 |
| ЛР6 | [lab-06-api.md](docs/lab-06-api.md), [отчёт](docs/reports/lab-06.md) | API-модуль, mock, четыре состояния, 400/500/нет связи |
| ЛР7 | [lab-07-api.md](docs/lab-07-api.md), [отчёт](docs/reports/lab-07.md) | ASP.NET Core, порт 5000, Swagger, `/health`, `/info`, DI |
| ЛР8 | [lab-08-api.md](docs/lab-08-api.md), [отчёт](docs/reports/lab-08.md), [Postman-коллекция](docs/api-collection/access-requests.postman_collection.json) | REST заявок, валидация, 201/400/404/409, безопасный 500 |
| ЛР9 | [lab-09-db.md](docs/lab-09-db.md), [отчёт](docs/reports/lab-09.md) | PostgreSQL, три таблицы, ключи, CHECK, индексы, seed, JOIN и GROUP BY |
| ЛР10 | [lab-10-ef.md](docs/lab-10-ef.md), [отчёт](docs/reports/lab-10.md) | EF Core, `AppDbContext`, миграция, PostgreSQL, рестарт-тест |

## Как читать проект

1. Начать с [project-proposal.md](docs/project-proposal.md) — что за система и почему такая граница.
2. Затем [lab-01-requirements.md](docs/lab-01-requirements.md) — роли, требования и три критерия приёмки.
3. [architecture.md](docs/architecture.md) — из каких узлов состоит система.
4. [data-model.md](docs/data-model.md) — какие сущности и поля хранятся.
5. [api-contract.md](docs/api-contract.md) — какими запросами клиент работает с сервером.
6. [requirements-matrix.md](docs/requirements-matrix.md) — как требования связаны с моделью и API.
7. [lab-03-vue.md](docs/lab-03-vue.md), [lab-04-router.md](docs/lab-04-router.md), [lab-05-form.md](docs/lab-05-form.md) — как устроен клиент.
8. [lab-06-api.md](docs/lab-06-api.md) — API-модуль, mock и состояния интерфейса.
9. [lab-07-api.md](docs/lab-07-api.md) — каркас сервера, Swagger и DI.
10. [lab-08-api.md](docs/lab-08-api.md) — REST заявок и валидация.
11. [lab-09-db.md](docs/lab-09-db.md) — SQL-схема, индексы и обязательные запросы.
12. [lab-10-ef.md](docs/lab-10-ef.md) — EF Core, миграции и хранение заявок в PostgreSQL.

## Воспроизводимый запуск

Клиент:

```powershell
cd frontend
Copy-Item .env.example .env
npm install
npm run dev
```

Сервер (ЛР10):

```bash
createdb vpn_access_ef
cd backend
dotnet tool install --global dotnet-ef --version 9.0.4
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=vpn_access_ef;Username=postgres;Password=ВАШ_ПАРОЛЬ"
dotnet restore
dotnet ef database update
dotnet run
```

Учебная SQL-схема ЛР9 (отдельная БД, не для EF Core):

```bash
createdb vpn_access
psql -d vpn_access -f db/schema.sql
psql -d vpn_access -f db/seed.sql
psql -d vpn_access -f db/queries.sql
```

Клиент открывается на `http://localhost:5173`, сервер — на `http://localhost:5000`. Swagger и `/health` проверяются отдельно. Клиент пока работает с mock; реальное подключение — в ЛР12.

## Что дальше

- **ЛР11:** аутентификация и роли `Employee`, `SecurityAdmin`, `SecurityHead`.
- **ЛР12:** отключить mock и подключить клиент к реальному API.

Имена полей и путей из ЛР2 не меняются: по ним уже написаны документы, клиент и сервер.
