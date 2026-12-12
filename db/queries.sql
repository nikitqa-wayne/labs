-- ============================================================
-- ЛР9. Обязательные запросы к учебной базе VPN-заявок
--
-- Запуск: psql -d vpn_access -f db/queries.sql
-- Ничего не изменяет, кроме учебной проверки CHECK в конце.
-- ============================================================

-- 1. Фильтр по статусу и сортировка по дате.
-- Показывает только новые заявки, сначала самые свежие.
SELECT request_number,
       purpose,
       status,
       created_at
FROM access_requests
WHERE status = 'New'
ORDER BY created_at DESC;

-- 2. JOIN со справочником контуров.
-- В результате видно название контура, а не только contour_id.
SELECT ar.request_number,
       ar.purpose,
       nc.code AS contour_code,
       nc.name AS contour_name,
       ar.status
FROM access_requests AS ar
JOIN network_contours AS nc
    ON nc.id = ar.contour_id
ORDER BY ar.created_at DESC;

-- 3. GROUP BY по статусу.
-- Сводка для руководителя: сколько заявок в каждом состоянии.
SELECT status,
       COUNT(*) AS requests_count
FROM access_requests
GROUP BY status
ORDER BY status;

-- 4. JOIN + GROUP BY по контурам.
-- Показывает, сколько заявок каждого статуса приходится на контур.
SELECT nc.code AS contour_code,
       nc.name AS contour_name,
       ar.status,
       COUNT(*) AS requests_count
FROM network_contours AS nc
JOIN access_requests AS ar
    ON ar.contour_id = nc.id
GROUP BY nc.code, nc.name, ar.status
ORDER BY nc.code, ar.status;

-- 5. Проверка ограничения CHECK.
-- Пробуем вставить заведомо недопустимый статус Done.
-- Вложенный блок перехватывает ошибку check_violation и печатает NOTICE,
-- поэтому рабочий скрипт не падает и ошибочная строка не сохраняется.
DO $$
BEGIN
    BEGIN
        INSERT INTO access_requests (
            request_number, purpose, justification, status,
            contour_id, created_by_user_id
        )
        VALUES (
            'VPN-2099-999',
            'Проверка недопустимого статуса',
            'Эта строка не должна сохраниться из-за ограничения CHECK.',
            'Done',
            1,
            1
        );

        RAISE EXCEPTION 'Проверка не удалась: CHECK пропустил статус Done';
    EXCEPTION
        WHEN check_violation THEN
            RAISE NOTICE 'CHECK работает: %', SQLERRM;
    END;
END;
$$;
