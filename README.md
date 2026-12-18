# Лабораторные работы по курсу «РИС и Web»

## Информация о студенте

- **ФИО:** Карпухин Никита Дмитриевич
- **Группа:** ТРИС-3-23
- **Дисциплина:** Б1.В.ДЭ.01.02.02 · РИС и Web · КГЭУ
- **Тема:** Система управления заявками на предоставление удалённого доступа (VPN)
- **Статус темы:** утверждено (18.12.2026)

## Технологический стек

| Слой | Технология | Порт в разработке |
|------|------------|-------------------|
| Клиент | Vue 3 + Vite + Vue Router, JavaScript | `5173` |
| Сервер | ASP.NET Core Web API, .NET 9 | `5000` |
| ORM | EF Core 9 + Npgsql 9.0.4 | — |
| Вход | JWT Bearer + ASP.NET Identity `PasswordHasher` | — |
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
| ЛР11 | Вход и права | JWT, `PasswordHasher`, 401/403, матрица ролей, XSS-проверка | Готово |
| ЛР12 | Сквозная сборка | Mock выключен, UI → API → PostgreSQL, один `id`, рестарт API | Готово |
| ЛР13 | Предзащита | Стенд по README, D-01/D-02 закрыты, три критерия на `id = 3`, демо 7 минут, записка | Готово |

## Структура репозитория

```text
.
|-- README.md
|-- .gitignore
|-- db/
|   |-- schema.sql                 # ЛР9: таблицы, ключи, CHECK, индексы
|   |-- seed.sql                   # ЛР9: 3 роли, 4 статуса, 4 пользователя, 3 контура, 7 заявок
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
|   |-- lab-11-auth.md             # ЛР11: JWT, роли, пароли
|   |-- lab-12-integration.md      # ЛР12: сквозной стенд
|   |-- lab-13-predefense.md       # ЛР13: предзащита и исправления
|   |-- acceptance-check.md        # ЛР12: три критерия ЛР1
|   |-- predefense-check.md        # ЛР13: дефекты, демо, вопросы
|   |-- kursovaya-zapiska.md       # ЛР13: пояснительная записка
|   |-- known-defects.md           # ЛР12–ЛР13: известные дефекты
|   |-- role-matrix.md             # ЛР11: роль × действие
|   |-- api-collection/
|   |   `-- access-requests.postman_collection.json
|   `-- reports/
|       |-- lab-02.md … lab-13.md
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
|       |-- authStore.js
|       |-- api/
|       |   |-- auth.js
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
    |-- backend.csproj              # EF Core, Npgsql, JWT, UserSecretsId
    |-- Program.cs                  # DbContext, JWT, CORS, scoped-сервисы
    |-- appsettings.json
    |-- appsettings.Development.json
    |-- appsettings.Development.json.example  # пример без пароля
    |-- backend.http
    |-- Properties/
    |   `-- launchSettings.json     # HTTP-порт 5000
    |-- Auth/
    |   |-- AuthService.cs
    |   `-- JwtOptions.cs
    |-- Controllers/
    |   |-- AuthController.cs       # POST /api/auth/login, GET /api/auth/me
    |   |-- InfoController.cs
    |   |-- TicketsController.cs
    |   `-- UsersController.cs      # GET /api/users?role=SecurityAdmin
    |-- Dtos/
    |   |-- CreateAccessRequestRequest.cs
    |   |-- AssignAccessRequestRequest.cs
    |   |-- ChangeStatusRequest.cs
    |   |-- AccessRequestResponse.cs
    |   |-- LoginRequest.cs
    |   |-- AuthResponse.cs
    |   `-- UserOptionResponse.cs
    |-- Services/
    |   |-- ITicketService.cs
    |   |-- TicketService.cs        # работа через AppDbContext
    |   `-- TicketOperationResult.cs
    |-- Models/
    |   |-- Ticket.cs
    |   |-- User.cs
    |   |-- NetworkContour.cs
    |   |-- Role.cs
    |   `-- AccessStatus.cs
    |-- Migrations/
    |   |-- 20261212092915_InitialCreate.cs
    |   |-- 20261212092915_InitialCreate.Designer.cs
    |   |-- 20261212100549_AddPasswordHashes.cs
    |   |-- 20261212100549_AddPasswordHashes.Designer.cs
    |   |-- 20261218125010_AddRolesAndStatuses.cs
    |   |-- 20261218125010_AddRolesAndStatuses.Designer.cs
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

`.env` хранится локально и не коммитится. В Git есть только `.env.example` без секретов; в нём уже стоит `VITE_USE_MOCK=false` и `VITE_API_BASE_URL=http://localhost:5000`.

## Запуск API

Нужны .NET SDK 9 и PostgreSQL 17.

```bash
createdb vpn_access_ef
cd backend
dotnet tool install --global dotnet-ef --version 9.0.4
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=vpn_access_ef;Username=postgres;Password=ВАШ_ПАРОЛЬ"
dotnet user-secrets set "Jwt:Key" "CHANGE_ME_TO_RANDOM_SECRET_32_PLUS_CHARACTERS"
dotnet restore
dotnet ef database update
dotnet run
```

Строка подключения и `Jwt:Key` хранятся в user-secrets и не попадают в Git. В `backend/appsettings.Development.json.example` есть пример без пароля и без ключа подписи.

Сервер слушает `http://localhost:5000`.

| Адрес | Что открывается |
|-------|-----------------|
| `http://localhost:5000/swagger` | Swagger UI в Development |
| `http://localhost:5000/health` | `200` и `ok` |
| `http://localhost:5000/info` | имя приложения, среда, версия, тип хранения |

**REST API читает и пишет PostgreSQL через EF Core.** После перезапуска сервера заявки остаются в базе. Миграция `InitialCreate` создаёт таблицы, `AddPasswordHashes` записывает хеши учебных паролей; `database update` повторно ничего не меняет.

**`/health` проверяет только доступность процесса (liveness), а не создание заявки.** Успешный `200` на `/health` не доказывает, что `POST /api/access-requests` уже готов; создание проверяется отдельным запросом.

## API заявок и вход (ЛР8–ЛР12)

| Метод и путь | Успех | Назначение |
|--------------|-------|------------|
| `POST /api/auth/login` | `200` | Логин и пароль → JWT |
| `GET /api/auth/me` | `200` | Текущий пользователь по токену |
| `GET /api/users?role=SecurityAdmin` | `200` | Активные администраторы ИБ для выбора исполнителя; только `SecurityAdmin` |
| `POST /api/access-requests` | `201` | Создать заявку |
| `GET /api/access-requests` | `200` | Список; пустой — `200 []` |
| `GET /api/access-requests/{id}` | `200` | Одна заявка |
| `PATCH /api/access-requests/{id}/assignee` | `200` | Назначить исполнителя |
| `PATCH /api/access-requests/{id}/status` | `200` | Сменить статус |

`DELETE` нет. Общего `PATCH` «обновить всё» нет: назначение и статус разделены.

| Код | Когда |
|-----|-------|
| `200` | Чтение, назначение, смена статуса, вход |
| `201` | Создание; в ответе `id`, `requestNumber`, `status: New` |
| `400` | Ошибка полей или неизвестный статус |
| `401` | Нет JWT, токен испорчен или истёк |
| `403` | Роль или владелец заявки не подходят |
| `404` | Нет заявки с таким `id` |
| `409` | Действие противоречит состоянию процесса |
| `405` | Например, `DELETE` |
| `500` | Неожиданный сбой; клиенту безопасный ProblemDetails |

Правила процесса: `New → InProgress` требует исполнителя; `InProgress → Closed` — только назначенный; отменить новую можно без исполнителя; `InProgress → Cancelled` — только назначенный. Повторная установка того же статуса и переходы из `Closed`/`Cancelled` — `409`.

Все маршруты `/api/access-requests` требуют `Authorization: Bearer <token>`. Создавать заявку может только `Employee`; назначать исполнителя и менять статус — только `SecurityAdmin`; менять статус можно только у заявки, назначенной на себя. `Employee` видит только свои заявки, `SecurityAdmin` и `SecurityHead` — все.

Учебные учётки: `i.petrov / Employee2026!` (сотрудник) и `a.smirnova / Security2026!` (администратор ИБ). Дополнительно: `d.orlov / Security2026!` — второй администратор для проверки `403`, `e.volkova / Head2026!` — начальник отдела. Пароли в PostgreSQL хранятся как хеши `PasswordHasher<User>`.

В интерфейсе администратор видит выбор исполнителя и кнопки «В работу», «Закрыть», «Отменить». Назначать можно только активного `SecurityAdmin`; назначение сотрудника даёт `409`. Причина отмены, если клиент её не передал, заполняется сервером, чтобы `CHECK` ЛР9 не давал `500`.

Для проверки безопасного `500` в Development можно отправить `X-Test-Crash: 1` при создании: сервер пишет одну строку в лог, клиент получает ProblemDetails без stack trace. В обычных запросах заголовок не используется.

### Коллекция запросов

`docs/api-collection/access-requests.postman_collection.json` — 8 запросов ЛР8: создание `201`, статус без исполнителя `409`, назначение и два перехода, короткая цель `400`, несуществующий `id` `404`, список `200`.

Импортировать в Postman; переменная `baseUrl = http://localhost:5000`. После создания коллекция сохраняет `ticketId`.

После ЛР11 защищённые запросы требуют JWT: сначала выполните `POST /api/auth/login`, затем добавьте заголовок `Authorization: Bearer <token>`. Без него API вернёт `401`.

## База данных (ЛР9)

SQL-схема лежит в `db/` и не зависит от backend: её можно выполнить в `psql` или pgAdmin.

| Файл | Что делает |
|------|------------|
| `db/schema.sql` | Создаёт `roles`, `statuses`, `users`, `network_contours`, `access_requests`, ключи, `CHECK` и индексы |
| `db/seed.sql` | Заполняет 3 роли, 4 статуса, 4 пользователя, 3 контура и 7 заявок |
| `db/queries.sql` | Фильтр, сортировка, `JOIN`, `GROUP BY` и проверка `CHECK` |

```bash
createdb vpn_access
psql -d vpn_access -f db/schema.sql
psql -d vpn_access -f db/seed.sql
psql -d vpn_access -f db/queries.sql
```

Схему и seed можно запускать повторно: `schema.sql` пересоздаёт только пять таблиц проекта, `seed.sql` очищает их через `TRUNCATE` и заполняет заново.

| Правило | Где закреплено |
|---------|----------------|
| Роли хранятся в справочнике | `roles(code PK, name)`, `users.role → roles.code` по FK `fk_users_role` |
| Статусы хранятся в справочнике | `statuses(code PK, name)`, `access_requests.status → statuses.code` по FK `fk_access_requests_status` |
| Только четыре статуса | `CHECK (status IN ('New', 'InProgress', 'Closed', 'Cancelled'))` + FK на `statuses` |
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
| `Role` | `roles` |
| `AccessStatus` | `statuses` |
| `NetworkContour` | `network_contours` |

`AppDbContext` задаёт `snake_case`-имена, длины, `CHECK`, внешние ключи и индексы. Миграция также добавляет 3 роли, 4 статуса, 6 пользователей и 3 контура; заявок при первом запуске нет.

```bash
cd backend
dotnet ef migrations add InitialCreate   # уже создана и лежит в Git
dotnet ef database update
```

Проверенный рестарт-тест: заявка `id = 2` (`VPN-2026-002`, статус `New`, исполнитель `5`) создана через API, API остановлен и запущен снова, `GET /api/access-requests/2` вернул те же поля. Повторный `database update` вывел `No migrations were applied`.

Автор новой заявки — текущий `Employee` из JWT. Причина отмены, если клиент её не передал, заполняется сервером, чтобы `CHECK` ЛР9 не давал `500`.

## Вход и права (ЛР11)

Выбран **JWT в заголовке `Authorization: Bearer`**. Пароли хешируются `PasswordHasher<User>` из ASP.NET Identity; в БД лежит hash длиной 84 символа, не учебный пароль.

| Логин | Роль | Пароль |
|-------|------|--------|
| `i.petrov` | `Employee` | `Employee2026!` |
| `a.smirnova` | `SecurityAdmin` | `Security2026!` |
| `d.orlov` | `SecurityAdmin` | `Security2026!` — второй админ для проверки чужой заявки |
| `e.volkova` | `SecurityHead` | `Head2026!` |

```text
POST /api/auth/login  → 200, token + user
GET  /api/auth/me     → 200, текущий пользователь
POST /api/access-requests без токена → 401
POST с ролью SecurityAdmin           → 403
PATCH .../status чужой заявки        → 403
PATCH .../status назначенной заявки  → 200
```

`Employee` создаёт заявки и видит только свои; `SecurityAdmin` назначает исполнителя и меняет статус только назначенных на себя; `SecurityHead` смотрит все заявки, но не меняет. Подробная матрица — [docs/role-matrix.md](docs/role-matrix.md).

JWT-ключ `Jwt:Key` и строка подключения хранятся в user-secrets или env и не попадают в Git. Миграция `AddPasswordHashes` заменяет учебные заглушки на настоящие хеши.

Vue выводит обоснование через `{{ item.justification }}`, без `v-html`; строка `<script>alert(1)</script>` остаётся текстом. Демо-режим `/?xss=1` показывает это на экране.

## Слои backend

| Папка | Назначение |
|-------|------------|
| `Auth/` | `AuthService` и настройки JWT |
| `Controllers/` | `/api/auth`, `/info`, `/api/access-requests` |
| `Dtos/` | входные и выходные DTO API, `LoginRequest`, `AuthResponse` |
| `Services/` | правила процесса и запись через `AppDbContext` |
| `Models/` | `Ticket`, `User`, `NetworkContour` |
| `Data/` | `AppDbContext` и настройка таблиц |
| `Migrations/` | `InitialCreate`, `AddPasswordHashes` и снимок модели |

`ITicketService` и `AuthService` зарегистрированы в `Program.cs` как scoped-сервисы, потому что `AppDbContext` живёт в пределах HTTP-запроса. Контроллер получает сервис через конструктор, а не создаёт через `new`. DTO не содержат `id`, `requestNumber` и `status` при создании — их задаёт сервер.

## Маршруты клиента

| Адрес | Компонент | Что видно |
|-------|-----------|-----------|
| `http://localhost:5173/` | `pages/TicketList.vue` | Список: загрузка / пусто / данные / ошибка |
| `http://localhost:5173/new` | `pages/TicketNew.vue` | Форма создания с проверкой и отправкой |
| `http://localhost:5173/login` | `pages/Login.vue` | Логин, пароль и кнопка входа |

Экран входа работает с `POST /api/auth/login` и сохраняет JWT. Mock отключён: `.env` и `.env.example` содержат `VITE_USE_MOCK=false`, поэтому список, создание, назначение и смена статуса идут в API. Без JWT router перенаправляет на `/login`.

## Артефакты ЛР2

| Требование карточки ЛР2 | Файл | Что внутри |
|--------------------------|------|------------|
| Схема из трёх узлов | [architecture.md](docs/architecture.md) | Vue `:5173` → ASP.NET Core `:5000` → PostgreSQL `:5432`, две стрелки, подпись «архитектура web-ИС семестра» |
| ER / data-model | [data-model.md](docs/data-model.md) | Три основные сущности, справочники ролей и статусов, ER-диаграмма, PK/FK, связи, `id ≠ requestNumber`, явная проверка 3НФ |
| Таблица API из пяти путей | [api-contract.md](docs/api-contract.md) | `GET` списка, `GET` по id, `POST`, два `PATCH`; `DELETE` отсутствует |
| Матрица критериев | [requirements-matrix.md](docs/requirements-matrix.md) | Требование → поле/сущность → запрос → критерий и наблюдаемый результат |

Все четыре файла лежат в `/docs` и связаны из этого README.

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
| ЛР9 | [lab-09-db.md](docs/lab-09-db.md), [отчёт](docs/reports/lab-09.md) | PostgreSQL, пять таблиц, справочники ролей и статусов с FK, ключи, CHECK, индексы, seed, JOIN и GROUP BY |
| ЛР10 | [lab-10-ef.md](docs/lab-10-ef.md), [отчёт](docs/reports/lab-10.md) | EF Core, `AppDbContext`, миграция, PostgreSQL, рестарт-тест |
| ЛР11 | [lab-11-auth.md](docs/lab-11-auth.md), [role-matrix.md](docs/role-matrix.md), [отчёт](docs/reports/lab-11.md) | JWT, `PasswordHasher`, 401/403, роли, XSS |
| ЛР12 | [lab-12-integration.md](docs/lab-12-integration.md), [acceptance-check.md](docs/acceptance-check.md), [known-defects.md](docs/known-defects.md), [отчёт](docs/reports/lab-12.md) | Сквозной стенд, один `id` в UI/Network/SQL, рестарт API |
| ЛР13 | [lab-13-predefense.md](docs/lab-13-predefense.md), [predefense-check.md](docs/predefense-check.md), [kursovaya-zapiska.md](docs/kursovaya-zapiska.md), [отчёт](docs/reports/lab-13.md) | Предзащита, D-01/D-02, три критерия на `id = 3`, демо 7 минут |

## Сквозной сценарий (ЛР12)

1. `i.petrov` входит и создаёт заявку на `/new`.
2. `a.smirnova` входит, назначает исполнителя `d.orlov` в списке.
3. `d.orlov` входит вторым пользователем и нажимает «В работу».
4. Один `id = 1` виден в UI, Network и SQL.
5. API остановлен и запущен снова — заявка на месте.

Результаты и скриншоты — в [acceptance-check.md](docs/acceptance-check.md) и [отчёте](docs/reports/lab-12.md); известные ограничения — в [known-defects.md](docs/known-defects.md).

## Предзащита (ЛР13)

На предзащите стенд проверен по README, исправлены два дефекта:

- **D-01:** назначение несуществующего пользователя теперь даёт `404`, неактивного — `409`;
- **D-02:** неактивный контур при создании даёт `400`.

Три критерия ЛР1 повторены на новом `id = 3` (`VPN-2026-003`): создание, назначение `d.orlov`, статус `InProgress`; после рестарта API запись на месте. Демо укладывается в 7 минут, записка — в [docs/kursovaya-zapiska.md](docs/kursovaya-zapiska.md). Подробности — в [predefense-check.md](docs/predefense-check.md).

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
13. [lab-11-auth.md](docs/lab-11-auth.md) и [role-matrix.md](docs/role-matrix.md) — вход, JWT и права ролей.
14. [lab-12-integration.md](docs/lab-12-integration.md) — сквозной стенд и проверка трёх критериев.
15. [lab-13-predefense.md](docs/lab-13-predefense.md), [predefense-check.md](docs/predefense-check.md) и [kursovaya-zapiska.md](docs/kursovaya-zapiska.md) — предзащита, дефекты и записка.

## Воспроизводимый запуск

Клиент:

```powershell
cd frontend
Copy-Item .env.example .env
npm install
npm run dev
```

Сервер (ЛР10–ЛР12):

```bash
createdb vpn_access_ef
cd backend
dotnet tool install --global dotnet-ef --version 9.0.4
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=vpn_access_ef;Username=postgres;Password=ВАШ_ПАРОЛЬ"
dotnet user-secrets set "Jwt:Key" "CHANGE_ME_TO_RANDOM_SECRET_32_PLUS_CHARACTERS"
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

Клиент открывается на `http://localhost:5173`, сервер — на `http://localhost:5000`. В `.env.example` уже стоит `VITE_USE_MOCK=false`; список, создание, назначение и статус идут через API с JWT. Mock в `mockTickets.js` остался только для демонстрационного режима.

## Что дальше

- Защита курсовой работы.
- D-03: причина отмены в API и UI — по согласованию с руководителем.
- Остальные открытые пункты — [docs/known-defects.md](docs/known-defects.md).

Имена полей и путей из ЛР2 не меняются: по ним уже написаны документы, клиент и сервер.
