# Пояснительная записка курсовой работы

| Поле | Значение |
|------|----------|
| Дисциплина | Б1.В.ДЭ.01.02.02 · РИС и Web |
| Студент / группа | Карпухин Никита Дмитриевич · ТРИС-3-23 |
| Тема | Система управления заявками на предоставление удалённого доступа (VPN) |
| Руководитель | Садриев Тимур Айратович |
| Год | 2026/2027 |

Рабочий Markdown-вариант записки. Оформление титула, шрифтов и объёма — по действующей УММ кафедры.

---

## 1. Анализ и требования

Предметная область — контролируемое предоставление сотрудникам ПАО НК «Роснефть» прав удалённого доступа к корпоративной сети через VPN. Заказчик — Департамент информационной безопасности. Процесс заменяет заявки по почте и в мессенджерах единым реестром со статусами и ответственным исполнителем.

Роли:

- **Сотрудник** (`Employee`) — создаёт заявку, видит только свои;
- **Администратор ИБ** (`SecurityAdmin`) — назначает исполнителя, меняет статус только назначенных на него заявок;
- **Начальник отдела ИБ** (`SecurityHead`) — смотрит список, не меняет данные.

Границы MVP и запас под ВКР зафиксированы в [project-proposal.md](project-proposal.md) и [lab-01-requirements.md](lab-01-requirements.md). В семестр не входят генерация VPN-конфигураций, Active Directory, мобильное приложение и биллинг.

Три обязательных критерия приёмки:

| Критерий | Дано | Когда | Тогда |
|----------|------|-------|-------|
| 1. Создать заявку | Сотрудник вошёл | Заполнил цель, контур, обоснование | `201`, `status = New`, есть `id` и номер |
| 2. Назначить исполнителя | Заявка в `New` | Администратор выбрал исполнителя | `200`, `assigneeUserId` сохранён, статус не изменился |
| 3. Взять в работу | Вошёл назначенный администратор | Перевёл в `InProgress` | `200`, статус изменён; чужой администратор получает `403` |

**Артефакты:** [project-proposal.md](project-proposal.md), [lab-01-requirements.md](lab-01-requirements.md), [requirements-matrix.md](requirements-matrix.md).

## 2. Проектирование и архитектура

Система состоит из трёх узлов:

```text
Браузер / Vue 3 (:5173) —HTTP/JSON→ ASP.NET Core (:5000) —SQL/EF Core→ PostgreSQL (:5432)
```

Это архитектура web-ИС семестра: браузер не подключается к PostgreSQL и не хранит пароль БД. Архитектурные решения — [architecture.md](architecture.md).

Модель данных:

- `users` — автор и исполнитель;
- `network_contours` — справочник сетевых контуров;
- `access_requests` — главный объект.

Ключи и связи: `PK id` у каждой таблицы; `access_requests.contour_id → network_contours.id`; `created_by_user_id → users.id`; `assignee_user_id → users.id` и допускает `NULL`. Статусы ограничены `CHECK` четырьмя значениями: `New`, `InProgress`, `Closed`, `Cancelled`. Название контура не дублируется в заявке — это 3НФ. Подробно — [data-model.md](data-model.md).

Назначение исполнителя и смена статуса — два разных `PATCH`. Контракт API — [api-contract.md](api-contract.md).

**Артефакты:** [architecture.md](architecture.md), [data-model.md](data-model.md), [api-contract.md](api-contract.md), [lab-02.md](reports/lab-02.md).

## 3. Клиентская часть

Стек: Vue 3, Vite, JavaScript, Vue Router. Три экрана:

| Адрес | Компонент | Назначение |
|-------|-----------|------------|
| `/` | `TicketList.vue` | Список, загрузка/пусто/данные/ошибка, действия администратора |
| `/new` | `TicketNew.vue` | Форма создания и клиентская проверка |
| `/login` | `Login.vue` | Вход по логину и паролю, JWT |

Клиент использует `fetch`; запросы идут на `http://localhost:5000`. Перед открытием списка router проверяет наличие JWT и перенаправляет гостя на `/login`. В шапке показываются ФИО и роль; ссылка «Создать» доступна только `Employee`.

В списке выведены `id` и `requestNumber`, обоснование выводится интерполяцией `{{ item.justification }}`, без `v-html`. Для администратора есть выбор исполнителя и кнопки «В работу», «Закрыть», «Отменить».

**Артефакты:** [frontend/](../frontend), [lab-12-integration.md](lab-12-integration.md), скриншот [UI](reports/img/lab-13-ui-inprogress.png).

## 4. Сервер и API

Стек: ASP.NET Core Web API, .NET 9, контроллеры, DTO, сервисный слой, Swagger.

| Метод | Путь | Назначение |
|-------|------|------------|
| `POST` | `/api/auth/login` | Вход, JWT |
| `GET` | `/api/auth/me` | Текущий пользователь |
| `GET` | `/api/users?role=SecurityAdmin` | Выбор исполнителя администратором |
| `POST` | `/api/access-requests` | Создать заявку |
| `GET` | `/api/access-requests` | Список |
| `GET` | `/api/access-requests/{id}` | Одна заявка |
| `PATCH` | `/api/access-requests/{id}/assignee` | Назначить исполнителя |
| `PATCH` | `/api/access-requests/{id}/status` | Сменить статус |

Коды: `200`, `201`, `400`, `401`, `403`, `404`, `409`, `405`, `500` (без stack trace клиенту). DTO отделены от сущностей; контроллер тонкий, правила — в `TicketService`. Коллекция Postman ЛР8 лежит в [api-collection/](api-collection/access-requests.postman_collection.json); после ЛР11 защищённые запросы требуют JWT.

Коды и запреты описаны в [api-contract.md](api-contract.md), [role-matrix.md](role-matrix.md), [lab-08-api.md](lab-08-api.md).

**Артефакты:** [backend/](../backend), [api-collection](api-collection/access-requests.postman_collection.json).

## 5. База данных

PostgreSQL 17; таблицы `roles`, `statuses`, `users`, `network_contours`, `access_requests`. Роль пользователя ссылается на `roles.code`, статус заявки — на `statuses.code` по внешним ключам. EF Core 9.0.4, миграции в Git:

- `20261212092915_InitialCreate`;
- `20261212100549_AddPasswordHashes`;
- `20261218125010_AddRolesAndStatuses`.

Схема и учебные SQL-запросы ЛР9 — [db/schema.sql](../db/schema.sql), [db/seed.sql](../db/seed.sql), [db/queries.sql](../db/queries.sql). Для API используется отдельная БД `vpn_access_ef`, схему создаёт миграция. Строка подключения и `Jwt:Key` хранятся в user-secrets/env и не входят в Git.

Проверено: после рестарта API заявка `id = 3` осталась в базе; `GET /api/access-requests/3` вернул `200`. Подробности — [lab-10-ef.md](lab-10-ef.md).

**Артефакты:** [db/](../db), [Migrations/](../backend/Migrations), [lab-09-db.md](lab-09-db.md).

## 6. Безопасность и тестирование

- Пароли — хеши `PasswordHasher<User>`, не открытый текст и не Base64.
- Аутентификация — JWT в `Authorization: Bearer`.
- `POST` без входа — `401`.
- Неподходящая роль — `403`.
- Чужая заявка — `403`: проверяются роль и `assigneeUserId`.
- Сотрудник видит только свои заявки.
- XSS: `<script>alert(1)</script>` в обосновании выводится текстом.
- CORS разрешает конкретные origin `http://localhost:5173` и `http://127.0.0.1:5173`.

Матрица ролей — [role-matrix.md](role-matrix.md). Проверка трёх критериев после исправлений — [acceptance-check.md](acceptance-check.md), [predefense-check.md](predefense-check.md).

**Артефакты:** [role-matrix.md](role-matrix.md), [lab-11-auth.md](lab-11-auth.md), [known-defects.md](known-defects.md).

## 7. Поставка и вывод

README — деплой-минимум для локального контура: создать БД, задать два секрета, применить миграции, запустить API и Vite. Облако не используется.

Выполнены три критерия ЛР1; сквозной сценарий пройден через UI → API → PostgreSQL; один `id` виден в UI, Network и SQL; данные сохраняются после рестарта API. Вход и роли реализованы в ЛР11.

Что не вошло в семестр: генерация VPN-конфигураций, Active Directory, мобильное приложение, биллинг. Запас под ВКР: письмо с ключом при `Closed`, согласование руководителем, аналитика отказов, L2TP/IPSec и учёт лицензий.

Известные ограничения: нет регистрации, причины отмены в UI, пагинации, отдельного экрана сводки и автоматизированного E2E-теста; JWT хранится в `localStorage`. Полный список — [known-defects.md](known-defects.md).

**Артефакты:** [README.md](../README.md), [acceptance-check.md](acceptance-check.md), [known-defects.md](known-defects.md), коммит `ff71e09` (ЛР12) и коммит ЛР13 в `main`.

---

## Приложение А. Трассировка трёх критериев

| Критерий ЛР1 | Где в UI | Запрос API | Где в БД |
|--------------|----------|------------|----------|
| 1. Создать | `/new`, строка `id 3 / VPN-2026-003` | `POST /api/access-requests → 201` | `access_requests WHERE id = 3` |
| 2. Назначить | выбор исполнителя в списке | `PATCH /api/access-requests/3/assignee → 200` | `assignee_user_id = 3` |
| 3. В работу | кнопка «В работу» | `PATCH /api/access-requests/3/status → 200` | `status = InProgress` |

## Приложение Б. Словарь своей темы

| Смысл на курсе | В проекте |
|-----------------|-----------|
| Заявка / Ticket | заявка на доступ, `/api/access-requests` |
| Справочник / Site | сетевой контур, `contourId` |
| Заголовок / title | `purpose` — цель доступа |
| Описание / description | `justification` — обоснование |
| Номер / number | `requestNumber` |
| Новый / New | `New` |
| В работе / InProgress | `InProgress` |
| Закрыт / Closed | `Closed` |
| Отменён / Cancelled | `Cancelled` |
