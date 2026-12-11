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
| База данных | PostgreSQL | `5432` |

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
| ЛР8+ | REST заявок, PostgreSQL, вход | Появятся в следующих работах | В плане |

## Структура репозитория

```text
.
|-- README.md
|-- .gitignore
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
|   `-- reports/
|       |-- lab-02.md
|       |-- lab-03.md
|       |-- lab-04.md
|       |-- lab-05.md
|       |-- lab-06.md
|       |-- lab-07.md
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
    |-- backend.csproj
    |-- Program.cs
    |-- appsettings.json
    |-- appsettings.Development.json
    |-- backend.http
    |-- Properties/
    |   `-- launchSettings.json     # HTTP-порт 5000
    |-- Controllers/
    |   |-- InfoController.cs
    |   `-- TicketsController.cs
    |-- Services/
    |   |-- ITicketService.cs
    |   `-- TicketService.cs
    |-- Models/
    |   `-- Ticket.cs
    `-- Data/
        `-- .gitkeep
```

`frontend/` — клиент. `backend/` — сервер ЛР7.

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

Нужен .NET SDK 8 или новее.

```bash
cd backend
dotnet restore
dotnet run
```

Сервер слушает `http://localhost:5000`.

| Адрес | Что открывается |
|-------|-----------------|
| `http://localhost:5000/swagger` | Swagger UI в Development |
| `http://localhost:5000/health` | `200` и `ok` |
| `http://localhost:5000/info` | имя приложения, среда, версия, тип хранения |
| `http://localhost:5000/api/access-requests` | `501` — заготовка, список появится в ЛР8 |

**Данные заявок пока в памяти, после перезапуска пропадут.** В ЛР7 операции с заявками ещё не реализованы: `GET /api/access-requests` отвечает `501 Not Implemented`, а настоящее создание появится в ЛР8.

**`/health` проверяет только доступность процесса (liveness), а не создание заявки.** Успешный `200` на `/health` не доказывает, что `POST /api/access-requests` уже готов.

## Слои backend

| Папка | Назначение |
|-------|------------|
| `Controllers/` | HTTP-контроллеры: `/info`, заготовка `/api/access-requests` |
| `Services/` | правила приложения и заготовка `ITicketService` |
| `Models/` | модели, начиная с `Ticket` |
| `Data/` | место для доступа к данным в ЛР9–ЛР10 |

`ITicketService` зарегистрирован в `Program.cs` через `AddSingleton`. `InfoController` получает его через конструктор, а не создаёт через `new`. Поэтому реализацию хранения можно заменить, не переписывая контроллер.

Swagger подключён в Development: `AddSwaggerGen`, `UseSwagger`, `UseSwaggerUI`. `bin/` и `obj/` исключены из Git.

## Маршруты клиента

| Адрес | Компонент | Что видно |
|-------|-----------|-----------|
| `http://localhost:5173/` | `pages/TicketList.vue` | Список: загрузка / пусто / данные / ошибка |
| `http://localhost:5173/new` | `pages/TicketNew.vue` | Форма создания с проверкой и отправкой |
| `http://localhost:5173/login` | `pages/Login.vue` | Логин, пароль и кнопка входа |

Меню собрано из `RouterLink`. `AppHeader` находится в `App.vue` снаружи `RouterView`.

`/new` — маршрут Vue, а не HTTP-запрос. Клиент пока работает с mock; отключение mock и подключение к реальному API — ЛР12.

## API и состояния клиента

Адрес API задаётся в `.env`:

```dotenv
VITE_API_BASE_URL=http://localhost:5000
VITE_USE_MOCK=true
```

| Функция | Назначение |
|---------|------------|
| `getTickets()` | Получить список заявок |
| `createTicket(body)` | Создать заявку и вернуть запись с `id`, `requestNumber`, `status` |
| `getApiErrorMessage(error)` | Превратить ошибку в понятный текст |

Список имеет четыре взаимоисключающих состояния: `loading`, `empty`, `data`, `error`. Форма блокирует кнопку на время запроса и различает `400`, `500` и отсутствие связи.

Для демонстрации mock: `/?empty=1`, `/?force500=1`, `/new?force500=1`, `/new?real=1`.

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
10. [frontend/src/api/tickets.js](frontend/src/api/tickets.js) и [backend/Program.cs](backend/Program.cs) — клиентский API-модуль и серверная точка входа.

## Воспроизводимый запуск

Клиент:

```powershell
cd frontend
Copy-Item .env.example .env
npm install
npm run dev
```

Сервер:

```bash
cd backend
dotnet restore
dotnet run
```

Клиент открывается на `http://localhost:5173`, сервер — на `http://localhost:5000`. Проверить сервер можно отдельно: Swagger, `/health`, `/info`. Клиент пока работает с mock; реальное подключение — в ЛР12.

## Что дальше

- **ЛР8:** REST заявок: `GET`/`POST`, валидация, `201`/`400`.
- **ЛР9–ЛР10:** PostgreSQL, SQL, EF Core и миграции.
- **ЛР11:** аутентификация и роли `Employee`, `SecurityAdmin`, `SecurityHead`.
- **ЛР12:** отключить mock и подключить клиент к реальному API.

Имена полей и путей из ЛР2 не меняются: по ним уже написаны документы, клиент и серверный каркас.
