# Проверка трёх критериев ЛР1 (сквозной стенд ЛР12)

**Дата проверки:** 15.12.2026 · **Стенд:** Vue `http://localhost:5173` → ASP.NET Core `http://localhost:5000` → PostgreSQL `vpn_access_ef`.

## 1. Один id

Создана и проведена через весь сценарий одна заявка:

```text
id = 1 · number = VPN-2026-001
```

Дальше везде проверяется именно `id = 1`.

## 2. Три критерия

| № | Шаг | Что ждали | Где смотреть | Результат |
|---|-----|-----------|--------------|-----------|
| 1 | Сотрудник `i.petrov` входит и создаёт заявку на экране `/new` | `POST 201`, запись в БД | UI: строка `id 1 / VPN-2026-001`; Network: `POST /api/access-requests → 201`, в теле `id: 1`; SQL: строка `WHERE id = 1` | Выполнено |
| 2 | Администратор `a.smirnova` входит и назначает исполнителя `d.orlov` через список | `PATCH 200`, `assignee_user_id = 3`, статус остался `New` | UI: «Орлов Дмитрий Викторович» в строке; Network: `PATCH .../1/assignee → 200`; SQL: `assignee_user_id = 3`, `status = New` | Выполнено |
| 3 | Исполнитель `d.orlov` входит вторым пользователем и нажимает «В работу» | `PATCH 200`, `status = InProgress` | UI: статус «В обработке»; Network: `PATCH .../1/status → 200`; SQL: `status = InProgress` | Выполнено |

## 3. SQL той же строки

```sql
SELECT id, request_number, status, assignee_user_id, created_by_user_id
FROM access_requests
WHERE id = 1;
```

```text
 id | request_number |   status   | assignee_user_id | created_by_user_id
----+----------------+------------+------------------+--------------------
  1 | VPN-2026-001   | InProgress |                3 |                  1
(1 row)
```

## 4. Network

| Запрос | Код | Ответ |
|--------|-----|-------|
| `POST /api/access-requests` | `201` | `{"id":1,"requestNumber":"VPN-2026-001","status":"New","assigneeUserId":null}` |
| `PATCH /api/access-requests/1/assignee` | `200` | `assigneeUserId: 3` |
| `PATCH /api/access-requests/1/status` | `200` | `status: "InProgress"` |

Запросы уходят на `http://localhost:5000`; CORS разрешает origin `http://localhost:5173`.

## 5. Рестарт API

1. API остановлен.
2. API запущен снова.
3. `GET /api/access-requests/1` вернул `200` и ту же заявку: `VPN-2026-001`, `InProgress`, `assigneeUserId: 3`.
4. `SELECT` в PostgreSQL показал ту же строку.

## 6. Доказательства

- [Скриншот UI](reports/img/lab-12-ui-inprogress.png)
- [Скриншот Network](reports/img/lab-12-network.png)
- [Скриншот SQL](reports/img/lab-12-sql.png)
- [Рестарт API](reports/img/lab-12-restart.png)
- [Отчёт ЛР12](reports/lab-12.md)
- [Известные дефекты](known-defects.md)
