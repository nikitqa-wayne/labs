# ЛР11. Вход и права

**Статус:** выполнено · **Отчёт:** [reports/lab-11.md](reports/lab-11.md)

## Цель

Добавить вход по логину и паролю, проверку ролей на сервере и запрет на изменение чужой заявки. Гость не создаёт записи, сотрудник не назначает исполнителя, администратор не меняет чужую заявку. Пароли хранятся только в виде хеша, а HTML из обоснования выводится текстом.

## Стек

- ASP.NET Core JWT Bearer 9.0.4;
- `PasswordHasher<User>` из ASP.NET Identity;
- EF Core 9.0.4 / PostgreSQL;
- Vue 3: `localStorage`, заголовок `Authorization`, интерполяция `{{ }}`.

Выбран **JWT в заголовке `Authorization`**, без cookie. Поэтому отдельная CSRF-защита для cookie в ЛР11 не настраивается.

## Файлы

| Файл | Назначение |
|------|------------|
| `backend/Auth/JwtOptions.cs` | Issuer, Audience, срок, ключ подписи |
| `backend/Auth/AuthService.cs` | Проверка пароля и выпуск JWT |
| `backend/Controllers/AuthController.cs` | `POST /api/auth/login`, `GET /api/auth/me` |
| `backend/Dtos/LoginRequest.cs` | Логин и пароль |
| `backend/Dtos/AuthResponse.cs` | Токен, срок, данные пользователя |
| `backend/Data/AppDbContext.cs` | Хеши учебных паролей в seed |
| `backend/Migrations/*AddPasswordHashes*` | Замена заглушек на настоящие хеши |
| `backend/Controllers/TicketsController.cs` | `[Authorize]`, роли, фильтр своих заявок |
| `backend/Services/TicketService.cs` | Автор из JWT, `403` для чужой заявки |
| `frontend/src/api/auth.js` | Вход, хранение JWT, `/me` |
| `frontend/src/authStore.js` | Реактивное состояние входа |
| `frontend/src/pages/Login.vue` | Форма входа |
| `frontend/src/components/AppHeader.vue` | Имя, роль и выход |
| `frontend/src/components/TicketTable.vue` | Безопасный вывод обоснования |
| `docs/role-matrix.md` | Матрица «роль × действие» |

## Учебные учётки

| Логин | Роль | Пароль | Зачем |
|-------|------|--------|-------|
| `i.petrov` | `Employee` | `Employee2026!` | Создаёт заявку, видит только свои |
| `a.smirnova` | `SecurityAdmin` | `Security2026!` | Назначает и меняет статус своих заявок |
| `d.orlov` | `SecurityAdmin` | `Security2026!` | Второй админ: чужой статус → `403` |
| `e.volkova` | `SecurityHead` | `Head2026!` | Смотрит список, не меняет |

Пароли учебные и разрешены в README. В PostgreSQL лежат не они, а хеши `PasswordHasher<User>` длиной 84 символа.

## Вход

```http
POST /api/auth/login
Content-Type: application/json

{
  "login": "i.petrov",
  "password": "Employee2026!"
}
```

Успех `200`:

```json
{
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "expiresAt": "2026-12-13T19:56:56+00:00",
  "user": {
    "id": 1,
    "login": "i.petrov",
    "fullName": "Петров Иван Сергеевич",
    "role": "Employee"
  }
}
```

Неверный пароль — `401` и ProblemDetails. Неактивный пользователь тоже не получает токен.

JWT содержит `sub`, `nameidentifier`, `name`, `role`, `fullName` и `jti`. Параметры проверки: issuer, audience, подпись, срок жизни, `ClockSkew = 30s`. Роль читается из claim `role`.

## Пароли

`PasswordHasher<User>` использует PBKDF2 с солью и итерациями. В БД:

```text
login      | hash_length | hash_prefix
i.petrov   |          84 | AQAAAAIAAYagAAAAEDiCTxfEYrCA...
```

Строка `Employee2026!` в таблице не встречается. Base64 и самописный hash не используются.

## Матрица ролей

| Действие | `Employee` | `SecurityAdmin` | `SecurityHead` | Гость |
|----------|------------|-----------------|----------------|-------|
| Создать заявку | да → `201` | нет → `403` | нет → `403` | нет → `401` |
| Назначить исполнителя | нет → `403` | да → `200` | нет → `403` | нет → `401` |
| Сменить статус своей | нет → `403` | да → `200` | нет → `403` | нет → `401` |
| Сменить статус чужой | нет → `403` | нет → `403` | нет → `403` | нет → `401` |
| Список | только свои | все | все | нет → `401` |
| Заявка по `id` | своя; чужая → `403` | любая | любая | нет → `401` |

Полная таблица с путями и проверками — [role-matrix.md](role-matrix.md).

## Где проверяется

| Проверка | Код |
|----------|-----|
| Нет/испорчен JWT | `401` от JWT middleware |
| `POST` не для `Employee` | `403` от `[Authorize(Roles = "Employee")]` |
| `PATCH` не для `SecurityAdmin` | `403` от `[Authorize(Roles = "SecurityAdmin")]` |
| Сотрудник читает чужую заявку | `403` в `TicketsController.GetById` |
| Администратор меняет чужую заявку | `403` из `TicketService.ChangeStatus` |
| Сотрудник видит чужие заявки в списке | Фильтр `created_by_user_id` в `TicketService.GetAll` |

Скрытая кнопка во Vue — только удобство. Все проверки повторяются на сервере.

## 401 и 403

- **401** — сервер не установил личность: нет токена, он испорчен или истёк.
- **403** — личность известна, но действие запрещено: не та роль или заявка назначена другому.

Поэтому гость получает `401`, а вошедший администратор на чужой заявке — `403`, не `409` и не `500`.

## Frontend

`Login.vue` отправляет логин и пароль в `POST /api/auth/login`. При успехе `authStore` сохраняет токен и пользователя в `localStorage`, после чего происходит переход на `/` или на `redirect` из query.

`AppHeader.vue` показывает ФИО, роль и кнопку «Выйти». Кнопка «Создать» отображается только роли `Employee`; сервер всё равно проверяет роль.

`tickets.js` добавляет `Authorization: Bearer <token>` к реальным запросам. С `?real=1` список и создание идут в API; по умолчанию пока используется mock, полное отключение — ЛР12.

## XSS

Обоснование выводится интерполяцией:

```html
<td class="cell-justification">{{ item.justification }}</td>
```

Строка `<script>alert(1)</script>` отображается как текст, `alert` не появляется. `v-html` для пользовательских данных не используется.

Для демонстрации есть mock-режим `/?xss=1`: он добавляет заявку с такой строкой. Это именно текст, а не HTML.

## Запуск

```bash
cd backend
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=vpn_access_ef;Username=postgres;Password=ВАШ_ПАРОЛЬ"
dotnet user-secrets set "Jwt:Key" "CHANGE_ME_TO_RANDOM_SECRET_32_PLUS_CHARACTERS"
dotnet ef database update
dotnet run
```

`Jwt:Key` должен быть не короче 32 байт. Секрет и пароль БД в Git не попадают; `appsettings.Development.json.example` содержит только пример без секретов.

## Проверка

| Сценарий | Ожидание |
|----------|----------|
| `POST /api/access-requests` без токена | `401` |
| `POST` с токеном `SecurityAdmin` | `403` |
| `PATCH .../assignee` с токеном `Employee` | `403` |
| `PATCH .../status` с токеном `Employee` | `403` |
| `PATCH .../status` администратором, назначенным на заявку | `200` |
| `PATCH .../status` другим администратором | `403` |
| `GET /api/access-requests` сотрудником | только свои |
| `GET /api/access-requests/{чужой id}` сотрудником | `403` |
| `GET /api/auth/me` с токеном | `200` |
| `<script>alert(1)</script>` в обосновании | текст в таблице, без `alert` |
| Пароль в БД | hash 84 символа |

## Ограничения

- Регистрация, восстановление пароля и управление пользователями не входят в ЛР11.
- Токен хранится в `localStorage`; для учебного проекта это допустимо, но не «банковский» уровень защиты.
- Список и создание во Vue по умолчанию ещё mock; полная интеграция — ЛР12.
- `SecurityHead` пока только читает список; отдельный экран сводки не делается.

## Итоговая проверка

- [x] Вход по логину и паролю
- [x] JWT в `Authorization`
- [x] Пароли — хеши `PasswordHasher`
- [x] `POST` без входа → `401`
- [x] Неподходящая роль → `403`
- [x] Чужая заявка → `403`
- [x] Назначенный администратор → `200`
- [x] Сотрудник видит только свои заявки
- [x] Матрица ролей лежит в `docs/`
- [x] `<script>` выводится текстом
- [x] Секреты не в Git
