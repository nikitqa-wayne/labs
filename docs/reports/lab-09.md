# Отчёт по лабораторной работе № 9

| Поле | Значение |
|------|----------|
| Дисциплина | Б1.В.ДЭ.01.02.02 · РИС и Web · КГЭУ |
| Студент | Карпухин Никита Дмитриевич |
| Группа | ТРИС-3-23 |
| Дата | 11.12.2026 |
| Обновлено | 18.12.2026 — справочники ролей и статусов, FK |
| № ЛР | 9 |
| Тема работы | PostgreSQL и SQL |
| Тема проекта | Система управления заявками на предоставление удалённого доступа (VPN) |

---

## 1. Цель

Перенести модель заявок из ЛР2 в PostgreSQL: создать таблицы со связями, ограничениями и индексами, заполнить учебными данными, выполнить выборки с фильтром, сортировкой, `JOIN` и `GROUP BY`, проверить ограничение `CHECK` и сохранность данных после перезапуска.

## 2. Что сделали

1. Создали папку `db/` с тремя скриптами: `schema.sql`, `seed.sql`, `queries.sql`.
2. Спроектировали таблицы `roles`, `statuses`, `users`, `network_contours`, `access_requests`.
3. Добавили первичные ключи, уникальные ограничения, внешние ключи и `CHECK`.
4. Ограничили статус четырьмя значениями: `New`, `InProgress`, `Closed`, `Cancelled`, и вынесли коды в справочник `statuses`.
5. Сделали `users.role` внешним ключом на `roles.code`, а `access_requests.status` — внешним ключом на `statuses.code`.
6. Сделали `assignee_user_id` необязательным, а `cancel_reason` обязательным для отменённой заявки.
7. Добавили индексы по роли, статусу, контуру, автору, исполнителю и дате создания.
8. Заполнили базу: 3 роли, 4 статуса, 4 пользователя, 3 контура, 7 заявок.
9. Написали четыре запроса: фильтр, `JOIN`, `GROUP BY` по статусу и сводку по контурам.
10. Проверили, что вставка статуса `Done` отклоняется ограничением `ck_access_requests_status`.
11. Проверили FK: удаление используемой роли или статуса блокируется (`fk_users_role`, `fk_access_requests_status`).
12. Повторно запустили схему и seed, перезапустили PostgreSQL и убедились, что 7 заявок остались на месте.

Клиент и ASP.NET Core на этой работе не менялись.

## 3. Файлы

| Файл | Что внутри |
|------|------------|
| `db/schema.sql` | Пять таблиц, ключи, `CHECK`, шесть индексов |
| `db/seed.sql` | 3 роли, 4 статуса, 4 пользователя, 3 контура, 7 заявок |
| `db/queries.sql` | Четыре выборки и проверка `CHECK` |
| `docs/lab-09-db.md` | Описание схемы и запросов |
| `docs/reports/lab-09.md` | Этот отчёт |

## 4. Схема

| Таблица | Назначение | Ключи и ограничения |
|---------|------------|---------------------|
| `roles` | Справочник ролей | `PK code`, `UNIQUE` не нужен: `code` уже PK |
| `statuses` | Справочник статусов | `PK code` |
| `users` | Автор и исполнитель заявки | `PK id`, `UNIQUE login`, `FK role → roles.code`, `CHECK role` |
| `network_contours` | Справочник сетевых контуров | `PK id`, `UNIQUE code` |
| `access_requests` | Заявка на доступ | `PK id`, `UNIQUE request_number`, четыре `FK`, `CHECK status` |

Основные связи:

- `users.role → roles.code` — обязательная, `fk_users_role`;
- `access_requests.status → statuses.code` — обязательная, `fk_access_requests_status`;
- `access_requests.contour_id → network_contours.id` — обязательная;
- `access_requests.created_by_user_id → users.id` — обязательная;
- `access_requests.assignee_user_id → users.id` — необязательная, допускает `NULL`.

Статус ограничен явно и дополнительно защищён FK на справочник:

```sql
CHECK (status IN ('New', 'InProgress', 'Closed', 'Cancelled'))
```

Для отменённой заявки отдельное ограничение требует `cancel_reason` длиной 5–300 символов.

Название контура не дублируется в заявке: в `access_requests` хранится только `contour_id`. Это то же решение, что зафиксировано в [data-model.md](../data-model.md) для 3НФ.

![Пять таблиц, справочники ролей и статусов, индексы](img/lab-09-schema.png)

На скриншоте `\dt` показывает пять таблиц, включая справочники `roles` и `statuses`; `\di` — индексы из `schema.sql` и служебные индексы первичных и уникальных ключей.

Справочники и внешние ключи:

![Справочники ролей и статусов, FK](img/lab-09-roles-statuses.png)

## 5. Учебные данные

`seed.sql` можно запускать повторно: он делает `TRUNCATE ... RESTART IDENTITY CASCADE` и заново заполняет таблицы.

| Таблица | Количество | Состав |
|---------|------------|--------|
| `roles` | 3 | `Employee`, `SecurityAdmin`, `SecurityHead` |
| `statuses` | 4 | `New`, `InProgress`, `Closed`, `Cancelled` |
| `users` | 4 | сотрудник, два администратора ИБ, начальник отдела |
| `network_contours` | 3 | `CORP`, `DMZ`, `OT` |
| `access_requests` | 7 | 2 `New`, 2 `InProgress`, 2 `Closed`, 1 `Cancelled` |

У новых заявок исполнитель не назначен (`NULL`). У отменённой заполнена причина. Этого достаточно, чтобы `GROUP BY` показал все четыре статуса.

## 6. Запрос 1 — фильтр и сортировка

```sql
SELECT request_number, purpose, status, created_at
FROM access_requests
WHERE status = 'New'
ORDER BY created_at DESC;
```

| `request_number` | `purpose` | `status` | `created_at` |
|------------------|-----------|----------|--------------|
| `VPN-2026-005` | Доступ к технологическому контуру для новой смены | `New` | `2026-11-14 08:20:00+03` |
| `VPN-2026-001` | Доступ к корпоративному контуру для удалённой работы | `New` | `2026-11-10 09:15:00+03` |

Вернулось 2 строки, сначала более свежая заявка.

![Запрос 1: фильтр и сортировка](img/lab-09-query-filter.png)

## 7. Запрос 2 — JOIN

```sql
SELECT ar.request_number, ar.purpose,
       nc.code AS contour_code, nc.name AS contour_name,
       ar.status
FROM access_requests AS ar
JOIN network_contours AS nc ON nc.id = ar.contour_id
ORDER BY ar.created_at DESC;
```

Вернулось 7 строк. В каждой строке есть `contour_code` и `contour_name`, а не только числовой `contour_id`.

| `request_number` | `contour_code` | `contour_name` | `status` |
|------------------|----------------|----------------|----------|
| `VPN-2026-006` | `CORP` | Корпоративный контур | `InProgress` |
| `VPN-2026-005` | `OT` | Технологический контур | `New` |
| `VPN-2026-002` | `DMZ` | Демилитаризованная зона | `InProgress` |
| `VPN-2026-001` | `CORP` | Корпоративный контур | `New` |
| `VPN-2026-004` | `CORP` | Корпоративный контур | `Cancelled` |
| `VPN-2026-003` | `OT` | Технологический контур | `Closed` |
| `VPN-2026-007` | `DMZ` | Демилитаризованная зона | `Closed` |

![Запрос 2: JOIN со справочником](img/lab-09-query-join.png)

## 8. Запрос 3 — GROUP BY по статусу

```sql
SELECT status, COUNT(*) AS requests_count
FROM access_requests
GROUP BY status
ORDER BY status;
```

| `status` | `requests_count` |
|----------|------------------|
| `Cancelled` | 1 |
| `Closed` | 2 |
| `InProgress` | 2 |
| `New` | 2 |

В выборке присутствуют все четыре статуса, поэтому ограничение `CHECK` и учебный seed согласованы.

![Запрос 3: GROUP BY по статусу](img/lab-09-query-group.png)

## 9. Запрос 4 — JOIN + GROUP BY по контурам

```sql
SELECT nc.code AS contour_code, nc.name AS contour_name,
       ar.status, COUNT(*) AS requests_count
FROM network_contours AS nc
JOIN access_requests AS ar ON ar.contour_id = nc.id
GROUP BY nc.code, nc.name, ar.status
ORDER BY nc.code, ar.status;
```

| `contour_code` | `contour_name` | `status` | `requests_count` |
|----------------|----------------|----------|------------------|
| `CORP` | Корпоративный контур | `Cancelled` | 1 |
| `CORP` | Корпоративный контур | `InProgress` | 1 |
| `CORP` | Корпоративный контур | `New` | 1 |
| `DMZ` | Демилитаризованная зона | `Closed` | 1 |
| `DMZ` | Демилитаризованная зона | `InProgress` | 1 |
| `OT` | Технологический контур | `Closed` | 1 |
| `OT` | Технологический контур | `New` | 1 |

Это сводка для начальника отдела ИБ: видно, сколько заявок каждого статуса относится к каждому контуру.

![Запрос 4: сводка по контурам](img/lab-09-query-contours.png)

## 10. Проверка CHECK и FK

Попытались вставить заявку со статусом `Done`:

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

PostgreSQL отказал:

```text
ERROR:  new row for relation "access_requests" violates check constraint "ck_access_requests_status"
DETAIL:  Failing row contains (10, VPN-2099-999, Проверка недопустимого статуса,
         Эта строка не должна сохраниться и..., Done, 1, 1, null, null, ...).
```

После ошибки:

```text
 requests_after_failed_insert
------------------------------
                            7
(1 row)
```

Ошибочная строка не сохранилась. В `queries.sql` та же проверка оформлена `DO`-блоком с перехватом `check_violation`, чтобы учебный скрипт не завершался аварийно.

Дополнительно проверены ещё два ограничения:

| Попытка | Ответ PostgreSQL |
|---------|------------------|
| `contour_id = 999` | `fk_access_requests_contour` — такого контура нет |
| `status = 'Cancelled'` без `cancel_reason` | `ck_access_requests_cancel_reason` — причина обязательна |
| `DELETE FROM roles WHERE code = 'Employee'` | `fk_users_role` — роль используется пользователями |
| `DELETE FROM statuses WHERE code = 'New'` | `fk_access_requests_status` — статус используется заявками |

После всех ошибок в таблице по-прежнему 7 строк.

![Проверка CHECK: статус Done отклонён](img/lab-09-check.png)

## 11. Повторный запуск и сохранность

| Проверка | Результат |
|----------|-----------|
| `schema.sql` запущен повторно | Таблицы созданы заново, ошибок нет |
| `seed.sql` запущен повторно | Данные очищены и заполнены снова |
| PostgreSQL остановлен и запущен | Сервер поднялся |
| `SELECT count(*) FROM access_requests` после перезапуска | `7` |
| `roles` / `statuses` после перезапуска | `3` / `4` |
| `users` / `network_contours` после перезапуска | `4` / `3` |

Данные сохраняются на диске и не зависят от жизни процесса ASP.NET Core. Это главное отличие от ЛР8, где список жил в памяти.

## 12. Индексы

| Индекс | Поле | Какой запрос ускоряет |
|--------|------|-----------------------|
| `ix_users_role` | `role` | Выборка пользователей по роли, `JOIN` с `roles` |
| `ix_access_requests_status` | `status` | `WHERE status = 'New'`, `GROUP BY status` |
| `ix_access_requests_contour` | `contour_id` | `JOIN` со справочником, фильтр по контуру |
| `ix_access_requests_created_by` | `created_by_user_id` | Список «мои заявки» |
| `ix_access_requests_assignee` | `assignee_user_id` | Список «назначенные мне» |
| `ix_access_requests_created_at` | `created_at DESC` | Сортировка списка по дате |

Индекс по статусу нужен, потому что список заявок часто открывают с фильтром «только новые». Индекс по `contour_id` нужен для соединения со справочником и фильтра по контуру.

## 13. Безопасность и Git

- В репозитории нет пароля PostgreSQL. Пароль задаётся при установке и вводится интерактивно.
- В `seed.sql` лежат учебные заглушки вместо настоящих хешей паролей.
- В Git нет дампа базы с локальными пользователями.
- `bin/`, `obj/`, временные каталоги PostgreSQL и node_modules не отслеживаются.

## 14. Ограничения

- ASP.NET Core пока не подключён к базе: это ЛР10.
- Vue продолжает работать с mock: реальные запросы — ЛР12.
- Схема учебная: нет резервного копирования, разграничения ролей СУБД и промышленной нагрузки.
- `DELETE` в REST API по-прежнему отсутствует; отмена заявки — это статус, а не удаление строки.

## 15. Что осталось на следующую работу

1. **ЛР10:** EF Core, миграции и подключение `TicketService` к PostgreSQL.
2. **ЛР11:** вход, роли и отказ `403` вместо временного `X-User-Id`.
3. **ЛР12:** отключить mock во Vue и подключить клиент к реальному API.

---

Подпись студента: __________ дата: __________
