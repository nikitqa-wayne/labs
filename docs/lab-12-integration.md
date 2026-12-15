# ЛР12. Сквозная сборка

**Статус:** выполнено · **Отчёт:** [reports/lab-12.md](reports/lab-12.md)

## Цель

Собрать Vue, ASP.NET Core и PostgreSQL в один стенд. Один и тот же `id` должен быть виден на экране, в Network и в SQL; после рестарта API запись остаётся. README должен позволять развернуть стенд с нуля.

## Стек

- Vue 3 + Vite 8.4.2, порт `5173`;
- ASP.NET Core Web API, .NET 9, порт `5000`;
- PostgreSQL 17, база `vpn_access_ef`;
- EF Core 9.0.4 + Npgsql;
- JWT Bearer, роли `Employee`, `SecurityAdmin`, `SecurityHead`.

## Что изменилось

| Было в ЛР11 | Стало в ЛР12 |
|-------------|--------------|
| `VITE_USE_MOCK=true` по умолчанию | `VITE_USE_MOCK=false` в `.env.example` и локальном `.env` |
| Список и создание работали с mock | Список, создание, назначение и статус идут в API |
| В списке не было действий | У администратора появились выбор исполнителя, «В работу», «Закрыть», «Отменить» |
| В строке не было `id` | В колонке номера видны `id` и `requestNumber` |
| Не было выбора исполнителя | Добавлен `GET /api/users?role=SecurityAdmin` для администратора |
| Не было сквозного доказательства | Пройден сценарий с `id = 1` и скриншотами |

## Файлы

| Файл | Назначение |
|------|------------|
| `frontend/.env.example` | `VITE_USE_MOCK=false`, `VITE_API_BASE_URL=http://localhost:5000` |
| `frontend/src/api/tickets.js` | `getTickets`, `createTicket`, `getUsers`, `assignTicket`, `changeTicketStatus` |
| `frontend/src/ticketsStore.js` | `replaceItem` для обновления строки после actions |
| `frontend/src/components/TicketTable.vue` | `id`, номер, действия, выбор исполнителя |
| `frontend/src/pages/TicketList.vue` | Загрузка пользователей, назначение, смена статуса |
| `frontend/src/router.js` | Guard: без JWT только `/login` |
| `backend/Controllers/UsersController.cs` | `GET /api/users?role=SecurityAdmin` для `SecurityAdmin` |
| `backend/Dtos/UserOptionResponse.cs` | Список активных администраторов |
| `backend/Services/TicketService.cs` | Назначать можно только `SecurityAdmin` |
| `docs/acceptance-check.md` | Таблица трёх критериев ЛР1 |
| `docs/known-defects.md` | Честный список дефектов и ограничений |

## Frontend

Локальный `.env`:

```dotenv
VITE_API_BASE_URL=http://localhost:5000
VITE_USE_MOCK=false
```

После изменения `.env` нужно перезапустить `npm run dev`. В Network запросы идут на `http://localhost:5000`, а не в `mockTickets.js`.

Router guard:

```js
if (to.name !== 'login' && !getToken()) {
  return { name: 'login', query: { redirect: to.fullPath } }
}
```

Это удобство навигации; серверные проверки JWT и ролей остаются обязательными.

## Действия в списке

| Роль | Что видит |
|------|-----------|
| `Employee` | Только свои заявки, кнопка «Новая заявка» |
| `SecurityAdmin` | Все заявки, выбор исполнителя для `New`, кнопки статуса для назначенных на себя |
| `SecurityHead` | Все заявки, без действий |

Для `SecurityAdmin` список исполнителей приходит из `GET /api/users?role=SecurityAdmin`. Эндпоинт возвращает активных пользователей указанной роли; без `role` — `400`, доступен только `SecurityAdmin`.

После `PATCH` строка обновляется через `replaceItem`, без полной перезагрузки страницы. При ошибке показывается `form-message--error` с текстом от сервера.

## CORS

В `Program.cs` разрешён конкретный origin:

```csharp
policy.WithOrigins("http://localhost:5173", "http://127.0.0.1:5173")
    .AllowAnyHeader()
    .AllowAnyMethod();
```

Cookie не используются, поэтому `AllowCredentials` не нужен. JWT передаётся в `Authorization`.

## Сквозной сценарий

1. `i.petrov` входит, открывает `/new` и создаёт заявку.
2. В списке и Network появляется `id = 1`, `VPN-2026-001`.
3. `a.smirnova` входит, выбирает исполнителя `d.orlov`.
4. `d.orlov` входит, видит заявку с кнопкой «В работу» и нажимает её.
5. UI показывает `id 1`, `VPN-2026-001`, «В обработке».
6. SQL возвращает строку `id = 1`, `status = InProgress`, `assignee_user_id = 3`.
7. API остановлен и запущен снова; `GET /api/access-requests/1` возвращает ту же строку.

Подробности и скриншоты — в [acceptance-check.md](acceptance-check.md) и [отчёте](reports/lab-12.md).

## Запуск

```bash
# 1. База
createdb vpn_access_ef

# 2. Backend
cd backend
dotnet tool install --global dotnet-ef --version 9.0.4
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=vpn_access_ef;Username=postgres;Password=ВАШ_ПАРОЛЬ"
dotnet user-secrets set "Jwt:Key" "CHANGE_ME_TO_RANDOM_SECRET_32_PLUS_CHARACTERS"
dotnet restore
dotnet ef database update
dotnet run
```

```bash
# 3. Frontend, второй терминал
cd frontend
Copy-Item .env.example .env
npm install
npm run dev
```

Адреса:

- Vue — `http://localhost:5173`;
- API — `http://localhost:5000`;
- Swagger — `http://localhost:5000/swagger`;
- PostgreSQL — `localhost:5432`.

## Проверка

1. Открыть `http://localhost:5173`, войти `i.petrov / Employee2026!`.
2. Создать заявку на `/new`, записать `id` и номер.
3. В Network найти `POST /api/access-requests` → `201`, в Response — тот же `id`.
4. Войти `a.smirnova / Security2026!`, назначить исполнителя.
5. Войти `d.orlov / Security2026!`, нажать «В работу».
6. Выполнить SQL:

   ```sql
   SELECT id, request_number, status, assignee_user_id
   FROM access_requests
   WHERE id = 1;
   ```

7. Остановить API, запустить снова, обновить список или выполнить `GET /api/access-requests/1`.

## Известные ограничения

Список — в [known-defects.md](known-defects.md). Главные: нет регистрации, причины отмены в UI, пагинации и автоматизированных E2E-тестов; JWT хранится в `localStorage`.

## Итоговая проверка

- [x] `VITE_USE_MOCK=false`
- [x] Запросы Vue идут на порт `5000`
- [x] CORS разрешает `5173`
- [x] Создание заявки через UI
- [x] Назначение исполнителя через UI
- [x] `New → InProgress` через UI вторым пользователем
- [x] Один `id` в UI, Network и SQL
- [x] Запись сохраняется после рестарта API
- [x] README позволяет развернуть стенд с нуля
- [x] Таблица критериев и список дефектов лежат в `docs/`
