-- ============================================================
-- ЛР9. Учебные данные для схемы VPN-заявок
--
-- Скрипт можно запускать повторно: он очищает только таблицы
-- проекта и заново заполняет их. Паролей и реальных хешей здесь нет:
-- password_hash — учебная заглушка, вход в ЛР11 будет отдельно.
-- ============================================================

BEGIN;

TRUNCATE TABLE access_requests, network_contours, users, roles, statuses
    RESTART IDENTITY CASCADE;

-- Справочник ролей. Английские коды используются в API, name — для экрана.
INSERT INTO roles (code, name)
VALUES
    ('Employee',     'Сотрудник'),
    ('SecurityAdmin', 'Администратор ИБ'),
    ('SecurityHead', 'Начальник отдела ИБ');

-- Справочник статусов заявки. Коды сохраняются в JSON и SQL.
INSERT INTO statuses (code, name)
VALUES
    ('New',        'Новая'),
    ('InProgress', 'В обработке'),
    ('Closed',     'Выполнено'),
    ('Cancelled',  'Отклонено');

-- 4 пользователя: сотрудник, два администратора ИБ и начальник отдела.
INSERT INTO users (id, login, full_name, role, password_hash, is_active, created_at)
OVERRIDING SYSTEM VALUE
VALUES
    (1, 'i.petrov',   'Петров Иван Сергеевич',       'Employee',      '$2b$12$DEMO_HASH_EMPLOYEE_000000000000000000000000000000000000', true,  timestamptz '2026-10-01 08:00:00+03'),
    (2, 'a.smirnova', 'Смирнова Анна Павловна',      'SecurityAdmin', '$2b$12$DEMO_HASH_ADMIN_ONE_00000000000000000000000000000000000', true,  timestamptz '2026-10-01 08:05:00+03'),
    (3, 'd.orlov',    'Орлов Дмитрий Викторович',    'SecurityAdmin', '$2b$12$DEMO_HASH_ADMIN_TWO_00000000000000000000000000000000000', true,  timestamptz '2026-10-01 08:10:00+03'),
    (4, 'e.volkova',  'Волкова Елена Михайловна',    'SecurityHead',  '$2b$12$DEMO_HASH_HEAD_0000000000000000000000000000000000000000', true,  timestamptz '2026-10-01 08:15:00+03');

-- 3 сетевых контура — справочник, на который ссылается заявка.
INSERT INTO network_contours (id, code, name, description, is_active)
OVERRIDING SYSTEM VALUE
VALUES
    (1, 'CORP', 'Корпоративный контур', 'Основные информационные системы и файловые ресурсы компании.', true),
    (2, 'DMZ',  'Демилитаризованная зона', 'Публичные сервисы, доступные из внешней сети.', true),
    (3, 'OT',   'Технологический контур', 'АСУ ТП и оборудование производственного участка.', true);

-- 7 заявок: представлены все четыре статуса.
-- У новых заявок assignee_user_id = NULL, у отменённой заполнена причина.
INSERT INTO access_requests (
    id, request_number, purpose, justification, status,
    contour_id, created_by_user_id, assignee_user_id, cancel_reason,
    created_at, updated_at
)
OVERRIDING SYSTEM VALUE
VALUES
    (1, 'VPN-2026-001',
     'Доступ к корпоративному контуру для удалённой работы',
     'Согласован перевод сотрудника на удалённый режим, нужен доступ к общим документам.',
     'New', 1, 1, NULL, NULL,
     timestamptz '2026-11-10 09:15:00+03', timestamptz '2026-11-10 09:15:00+03'),

    (2, 'VPN-2026-002',
     'Подключение к DMZ для проверки внешнего портала',
     'Проверяем доступность портала после обновления, нужен временный VPN-доступ.',
     'InProgress', 2, 4, 2, NULL,
     timestamptz '2026-11-12 10:40:00+03', timestamptz '2026-11-12 11:05:00+03'),

    (3, 'VPN-2026-003',
     'Доступ к технологическому контуру участка № 4',
     'Инженеру нужен доступ к оборудованию участка для плановой диагностики.',
     'Closed', 3, 1, 3, NULL,
     timestamptz '2026-11-05 08:30:00+03', timestamptz '2026-11-07 16:20:00+03'),

    (4, 'VPN-2026-004',
     'Доступ к корпоративному контуру для подрядчика',
     'Подрядчик запросил доступ к проектной документации на время работ.',
     'Cancelled', 1, 4, 2, 'Договор с подрядчиком не продлён, доступ не требуется.',
     timestamptz '2026-11-08 13:10:00+03', timestamptz '2026-11-09 09:45:00+03'),

    (5, 'VPN-2026-005',
     'Доступ к технологическому контуру для новой смены',
     'Новый сотрудник выходит в смену, ему нужен доступ к журналу оборудования.',
     'New', 3, 1, NULL, NULL,
     timestamptz '2026-11-14 08:20:00+03', timestamptz '2026-11-14 08:20:00+03'),

    (6, 'VPN-2026-006',
     'Доступ к корпоративному контуру для аудита',
     'Внутренний аудит запросил доступ к документам за прошлый квартал.',
     'InProgress', 1, 1, 2, NULL,
     timestamptz '2026-11-15 14:10:00+03', timestamptz '2026-11-15 14:30:00+03'),

    (7, 'VPN-2026-007',
     'Доступ к DMZ для настройки резервного канала',
     'Настраиваем резервный канал связи, нужен доступ к тестовому сегменту DMZ.',
     'Closed', 2, 4, 3, NULL,
     timestamptz '2026-11-02 11:00:00+03', timestamptz '2026-11-03 17:10:00+03');

-- После явных id последовательности identity должны продолжить
-- нумерацию с максимального значения, а не с единицы.
SELECT setval(pg_get_serial_sequence('users', 'id'), (SELECT max(id) FROM users));
SELECT setval(pg_get_serial_sequence('network_contours', 'id'), (SELECT max(id) FROM network_contours));
SELECT setval(pg_get_serial_sequence('access_requests', 'id'), (SELECT max(id) FROM access_requests));

COMMIT;
