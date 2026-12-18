# ЛР9. PostgreSQL и SQL

**Статус:** выполнено · **Отчёт:** [reports/lab-09.md](reports/lab-09.md)

> Документ описывает SQL-схему ЛР9. В ЛР10 сервер подключён к PostgreSQL через EF Core; см. [lab-10-ef.md](lab-10-ef.md).

## Цель

Перенести модель заявок из ЛР2 в PostgreSQL: создать таблицы со связями, ограничениями и индексами, заполнить учебными данными и выполнить выборки с фильтром, сортировкой, `JOIN` и `GROUP BY`. Подключать C# к базе на этой работе не нужно: это ЛР10.

## Стек

- PostgreSQL 17;
- `psql` или pgAdmin 4;
- SQL: `CREATE TABLE`, `INSERT`, `SELECT`, `JOIN`, `GROUP BY`, `CREATE INDEX`.

## Что сделано

В ЛР8 заявки хранились в списке внутри процесса ASP.NET Core и пропадали после перезапуска. В ЛР9 для них создана отдельная учебная база:

- `db/schema.sql` — пять таблиц: справочники `roles` и `statuses` и основные `users`, `network_contours`, `access_requests`; первичные и внешние ключи, ограничения `CHECK`, индексы;
- `db/seed.sql` — 3 роли, 4 статуса, 4 пользователя, 3 сетевых контура и 7 заявок;
- `db/queries.sql` — фильтр, сортировка, `JOIN`, `GROUP BY` и проверка ограничения статуса.

Клиент и сервер на этой работе не менялись: браузер по-прежнему не подключается к базе напрямую, а ASP.NET Core пока работает с данными в памяти. Подключение EF Core — ЛР10.

## Файлы

| Файл | Назначение |
|------|------------|
| `db/schema.sql` | Создание схемы; можно запускать повторно |
| `db/seed.sql` | Учебное заполнение; можно запускать повторно |
| `db/queries.sql` | Обязательные выборки и проверка `CHECK` |
| `docs/reports/lab-09.md` | Отчёт с результатами выполнения |
| `docs/reports/img/lab-09-*.png` | Скриншоты схемы и запросов |

## Запуск

### Через `psql`

```bash
createdb vpn_access
psql -d vpn_access -f db/schema.sql
psql -d vpn_access -f db/seed.sql
psql -d vpn_access -f db/queries.sql
```

Пароль PostgreSQL задаётся при установке и вводится интерактивно. В репозитории пароля нет.

### Через pgAdmin

1. Создать учебную базу `vpn_access` (не работать в служебной `postgres`).
2. Открыть Query Tool для этой базы.
3. Выполнить `db/schema.sql`.
4. Выполнить `db/seed.sql`.
5. Выполнить `db/queries.sql`.
6. Сохранить результат каждого запроса.

### Повторный запуск

`schema.sql` в начале удаляет только пять таблиц проекта в правильном порядке:

```sql
DROP TABLE IF EXISTS access_requests;
DROP TABLE IF EXISTS network_contours;
DROP TABLE IF EXISTS users;
DROP TABLE IF EXISTS roles;
DROP TABLE IF EXISTS statuses;
```

Затем таблицы создаются заново. Это учебное пересоздание схемы, а не операция приложения: в REST API `DELETE` по-прежнему отсутствует.

`seed.sql` очищает те же таблицы через `TRUNCATE ... RESTART IDENTITY CASCADE` и заполняет их заново. Поэтому оба скрипта можно запускать повторно без ручной очистки базы.

## Схема

### `roles` — справочник ролей

| Поле | Тип | Ограничение |
|------|-----|-------------|
| `code` | `varchar(32)` | `PRIMARY KEY`; `Employee`, `SecurityAdmin`, `SecurityHead` |
| `name` | `varchar(120)` | `NOT NULL`, подпись для экрана |

`users.role` — внешний ключ `fk_users_role` на `roles.code`. Роль не является свободной строкой в пользователе.

### `statuses` — справочник статусов

| Поле | Тип | Ограничение |
|------|-----|-------------|
| `code` | `varchar(16)` | `PRIMARY KEY`; `New`, `InProgress`, `Closed`, `Cancelled` |
| `name` | `varchar(120)` | `NOT NULL`, подпись для экрана |

`access_requests.status` — внешний ключ `fk_access_requests_status` на `statuses.code`. Английские коды остаются в API и JSON.

### `users` — пользователи

| Поле | Тип | Ограничение |
|------|-----|-------------|
| `id` | `bigint` | `PRIMARY KEY`, `GENERATED ALWAYS AS IDENTITY` |
| `login` | `varchar(64)` | `NOT NULL`, `UNIQUE`, латиница/цифры/точка/дефис/подчёркивание |
| `full_name` | `varchar(120)` | `NOT NULL`, 1–120 символов |
| `role` | `varchar(32)` | `NOT NULL`, `FK → roles.code`; `Employee`, `SecurityAdmin`, `SecurityHead` |
| `password_hash` | `varchar(255)` | `NOT NULL`; в API не возвращается |
| `is_active` | `boolean` | `NOT NULL`, по умолчанию `true` |
| `created_at` | `timestamptz` | `NOT NULL`, по умолчанию `now()` |

В учебном seed лежат не настоящие хеши, а заглушки. Паролей в открытом виде в базе и в Git нет.

### `network_contours` — справочник контуров

| Поле | Тип | Ограничение |
|------|-----|-------------|
| `id` | `bigint` | `PRIMARY KEY` |
| `code` | `varchar(32)` | `NOT NULL`, `UNIQUE`, например `CORP`, `DMZ`, `OT` |
| `name` | `varchar(120)` | `NOT NULL`, название для человека |
| `description` | `varchar(500)` | `NULL` |
| `is_active` | `boolean` | `NOT NULL`, по умолчанию `true` |

Название контура хранится только здесь. В заявке остаётся числовой `contour_id`, поэтому переименование контура не требует менять сотни строк и не нарушает 3НФ.

### `access_requests` — заявки

| Поле | Тип | Ограничение |
|------|-----|-------------|
| `id` | `bigint` | `PRIMARY KEY` |
| `request_number` | `varchar(20)` | `NOT NULL`, `UNIQUE`, формат `VPN-ГГГГ-ННН` |
| `purpose` | `varchar(80)` | `NOT NULL`, 5–80 символов после `btrim` |
| `justification` | `varchar(500)` | `NOT NULL`, 10–500 символов после `btrim` |
| `status` | `varchar(16)` | `NOT NULL`, `FK → statuses.code`; только четыре кода |
| `contour_id` | `bigint` | `NOT NULL`, `FK → network_contours.id` |
| `created_by_user_id` | `bigint` | `NOT NULL`, `FK → users.id` |
| `assignee_user_id` | `bigint` | `NULL`, `FK → users.id` |
| `cancel_reason` | `varchar(300)` | `NULL`; обязателен при `Cancelled` |
| `created_at` | `timestamptz` | `NOT NULL`, по умолчанию `now()` |
| `updated_at` | `timestamptz` | `NOT NULL`, по умолчанию `now()` |

Ограничение статуса:

```sql
CHECK (status IN ('New', 'InProgress', 'Closed', 'Cancelled'))
```

Значения `Done`, `NEW`, `Новая` и числа не принимаются. Для отменённой заявки отдельное ограничение требует причину длиной 5–300 символов:

```sql
CHECK (
    status <> 'Cancelled'
    OR (
        cancel_reason IS NOT NULL
        AND char_length(btrim(cancel_reason)) BETWEEN 5 AND 300
    )
)
```

`assignee_user_id` допускает `NULL`: сразу после создания исполнитель ещё не назначен. Это то же правило, что в модели ЛР2 и в API ЛР8.

### Связи

| Связь | Кардинальность | Правило |
|-------|----------------|---------|
| `network_contours` → `access_requests` | 1 : N | У заявки ровно один контур |
| `users` → `access_requests` (автор) | 1 : N | У заявки всегда есть автор |
| `users` → `access_requests` (исполнитель) | 0..1 : N | Исполнитель может быть не назначен |
| `roles` → `users` | 1 : N | Роль пользователя хранится в `roles`, `users.role → roles.code` |
| `statuses` → `access_requests` | 1 : N | Статус заявки хранится в `statuses`, `access_requests.status → statuses.code` |

Внешние ключи не позволяют сослаться на несуществующую роль, статус, контур или пользователя. Это проверяет сама база, а не только код приложения.

## Индексы

| Индекс | Поле | Зачем |
|--------|------|-------|
| `ix_users_role` | `users(role)` | Выборка пользователей по роли и `JOIN` со справочником ролей |
| `ix_access_requests_status` | `access_requests(status)` | Фильтр `WHERE status = 'New'` и `GROUP BY status` |
| `ix_access_requests_contour` | `access_requests(contour_id)` | `JOIN` со справочником и фильтр по контуру |
| `ix_access_requests_created_by` | `access_requests(created_by_user_id)` | Список «мои заявки» |
| `ix_access_requests_assignee` | `access_requests(assignee_user_id)` | Список «назначенные мне» |
| `ix_access_requests_created_at` | `access_requests(created_at DESC)` | Сортировка списка по дате |

Два обязательных индекса — по статусу и по внешнему ключу справочника. Остальные добавлены под будущие экраны ЛР12: список своих заявок и список назначенных.

## Учебные данные

`seed.sql` содержит:

- 3 роли: `Employee`, `SecurityAdmin`, `SecurityHead`;
- 4 статуса: `New`, `InProgress`, `Closed`, `Cancelled`;
- 4 пользователя: сотрудник, два администратора ИБ и начальник отдела;
- 3 контура: `CORP`, `DMZ`, `OT`;
- 7 заявок: 2 `New`, 2 `InProgress`, 2 `Closed`, 1 `Cancelled`.

У новых заявок `assignee_user_id = NULL`. У отменённой заполнена `cancel_reason`. У закрытых и находящихся в работе заявок назначен исполнитель. Этого достаточно, чтобы `GROUP BY` показал все четыре группы, а `JOIN` — названия контуров.

После явной вставки `id` скрипт вызывает `setval` для последовательностей. Поэтому следующая заявка, созданная сразу после seed, получит `id = 8`, а не `1`.

## Запросы

### Фильтр и сортировка

```sql
SELECT request_number, purpose, status, created_at
FROM access_requests
WHERE status = 'New'
ORDER BY created_at DESC;
```

Возвращает две новые заявки: `VPN-2026-005` и `VPN-2026-001`, сначала более свежую.

### JOIN

```sql
SELECT ar.request_number, ar.purpose,
       nc.code AS contour_code, nc.name AS contour_name,
       ar.status
FROM access_requests AS ar
JOIN network_contours AS nc ON nc.id = ar.contour_id
ORDER BY ar.created_at DESC;
```

Возвращает 7 строк. В результате видно `contour_name`, а не только `contour_id`.

### GROUP BY по статусу

```sql
SELECT status, COUNT(*) AS requests_count
FROM access_requests
GROUP BY status
ORDER BY status;
```

Результат:

| `status` | `requests_count` |
|----------|------------------|
| `Cancelled` | 1 |
| `Closed` | 2 |
| `InProgress` | 2 |
| `New` | 2 |

### JOIN + GROUP BY по контурам

```sql
SELECT nc.code AS contour_code, nc.name AS contour_name,
       ar.status, COUNT(*) AS requests_count
FROM network_contours AS nc
JOIN access_requests AS ar ON ar.contour_id = nc.id
GROUP BY nc.code, nc.name, ar.status
ORDER BY nc.code, ar.status;
```

Показывает, сколько заявок каждого статуса приходится на каждый контур. Это сводка для начальника отдела ИБ.

## Проверка CHECK

Попытка вставить заявку со статусом `Done`:

```sql
INSERT INTO access_requests (
    request_number, purpose, justification, status, contour_id, created_by_user_id
)
VALUES (
    'VPN-2099-999',
    'Проверка недопустимого статуса',
    'Эта строка не должна сохраниться из-за ограничения CHECK.',
    'Done',
    1,
    1
);
```

PostgreSQL отвечает:

```text
ERROR:  new row for relation "access_requests" violates check constraint "ck_access_requests_status"
DETAIL:  Failing row contains (10, VPN-2099-999, ..., Done, 1, 1, ...).
```

После ошибки в таблице по-прежнему 7 строк. В `queries.sql` эта же проверка оформлена через `DO`-блок: он перехватывает `check_violation`, печатает `NOTICE` и не оставляет ошибочную строку.

Дополнительно проверено, что `contour_id = 999` отклоняется внешним ключом `fk_access_requests_contour`, а `Cancelled` без причины — ограничением `ck_access_requests_cancel_reason`.

## Повторный запуск и сохранность

Выполнено:

1. `schema.sql` запущен дважды — таблицы создаются заново без ошибок.
2. `seed.sql` запущен дважды — данные очищаются и заполняются снова.
3. PostgreSQL остановлен и запущен заново.
4. После перезапуска: `users = 4`, `network_contours = 3`, `access_requests = 7`.

Это подтверждает, что данные лежат на диске, а не в памяти процесса.

## Соответствие модели и API

| C# / JSON (ЛР2, ЛР8) | PostgreSQL (ЛР9) |
|----------------------|------------------|
| `requestNumber` | `request_number` |
| `purpose` | `purpose` |
| `justification` | `justification` |
| `contourId` | `contour_id` |
| `createdByUserId` | `created_by_user_id` |
| `assigneeUserId` | `assignee_user_id` |
| `cancelReason` | `cancel_reason` |
| `createdAt` | `created_at` |
| `updatedAt` | `updated_at` |

Статусы в базе и в API одинаковые: `New`, `InProgress`, `Closed`, `Cancelled`. Русские подписи остаются только в интерфейсе.

## Ограничения

- REST API всё ещё хранит заявки в памяти; подключение к PostgreSQL — ЛР10.
- Vue работает с mock; реальные запросы к API — ЛР12.
- В seed нет реальных пользователей, паролей и персональных данных.
- Локальный пароль PostgreSQL не хранится в репозитории.
- Схема рассчитана на учебную базу, а не на промышленную установку с резервным копированием и ролями доступа.

## Итоговая проверка

- [x] Есть пять таблиц: роли, статусы, пользователи, справочник контуров, заявки
- [x] У каждой таблицы есть первичный ключ
- [x] `users.role` ссылается на `roles.code` по FK
- [x] `access_requests.status` ссылается на `statuses.code` по FK
- [x] В заявке есть внешние ключи на контур, автора и исполнителя
- [x] `assignee_user_id` допускает `NULL`
- [x] Статус ограничен четырьмя значениями через `CHECK` и FK на справочник
- [x] У отменённой заявки обязательна причина
- [x] Есть индексы по статусу и `contour_id`
- [x] В seed представлены все четыре статуса
- [x] `JOIN` показывает название контура
- [x] `GROUP BY` считает заявки по статусам
- [x] `schema.sql` и `seed.sql` можно запускать повторно
- [x] После перезапуска PostgreSQL данные сохраняются
- [x] В Git нет паролей и реальных хешей
