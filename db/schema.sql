-- ============================================================
-- ЛР9. Схема учебной базы «Заявки на удалённый доступ (VPN)»
-- PostgreSQL 17
--
-- Скрипт можно запускать повторно: в начале удаляются только
-- таблицы этого проекта. Данные приложения в REST API не удаляются.
-- ============================================================

BEGIN;

DROP TABLE IF EXISTS access_requests;
DROP TABLE IF EXISTS network_contours;
DROP TABLE IF EXISTS users;
DROP TABLE IF EXISTS roles;
DROP TABLE IF EXISTS statuses;

-- ------------------------------------------------------------
-- Справочник ролей: пользователь ссылается на код роли по FK.
-- ------------------------------------------------------------
CREATE TABLE roles (
    code varchar(32)  NOT NULL,
    name varchar(120) NOT NULL,

    CONSTRAINT pk_roles PRIMARY KEY (code)
);

-- ------------------------------------------------------------
-- Справочник статусов заявки: статус хранится один раз здесь,
-- а access_requests.status ссылается на код по FK.
-- ------------------------------------------------------------
CREATE TABLE statuses (
    code varchar(16)  NOT NULL,
    name varchar(120) NOT NULL,

    CONSTRAINT pk_statuses PRIMARY KEY (code)
);

-- ------------------------------------------------------------
-- Пользователи: автор заявки и исполнитель — разные ссылки.
-- role — FK на справочник roles.code.
-- ------------------------------------------------------------
CREATE TABLE users (
    id            bigint GENERATED ALWAYS AS IDENTITY,
    login         varchar(64)  NOT NULL,
    full_name     varchar(120) NOT NULL,
    role          varchar(32)  NOT NULL,
    password_hash varchar(255) NOT NULL,
    is_active     boolean      NOT NULL DEFAULT true,
    created_at    timestamptz  NOT NULL DEFAULT now(),

    CONSTRAINT pk_users PRIMARY KEY (id),
    CONSTRAINT ux_users_login UNIQUE (login),
    CONSTRAINT ck_users_login
        CHECK (login ~ '^[a-z0-9][a-z0-9._-]{2,63}$'),
    CONSTRAINT ck_users_role
        CHECK (role IN ('Employee', 'SecurityAdmin', 'SecurityHead')),
    CONSTRAINT ck_users_full_name_length
        CHECK (char_length(btrim(full_name)) BETWEEN 1 AND 120),
    CONSTRAINT fk_users_role
        FOREIGN KEY (role) REFERENCES roles (code)
);

-- ------------------------------------------------------------
-- Справочник сетевых контуров. Название хранится один раз здесь,
-- в заявке остаётся только contour_id — это требование 3НФ.
-- ------------------------------------------------------------
CREATE TABLE network_contours (
    id          bigint GENERATED ALWAYS AS IDENTITY,
    code        varchar(32)  NOT NULL,
    name        varchar(120) NOT NULL,
    description varchar(500) NULL,
    is_active   boolean      NOT NULL DEFAULT true,

    CONSTRAINT pk_network_contours PRIMARY KEY (id),
    CONSTRAINT ux_network_contours_code UNIQUE (code),
    CONSTRAINT ck_network_contours_code
        CHECK (code ~ '^[A-Z][A-Z0-9_-]{1,31}$'),
    CONSTRAINT ck_network_contours_name_length
        CHECK (char_length(btrim(name)) BETWEEN 1 AND 120)
);

-- ------------------------------------------------------------
-- Главный объект — заявка на доступ.
-- contour_id — это site_id из методички: в нашем проекте справочник
-- называется network_contours, а не sites.
-- assignee_user_id допускает NULL: новая заявка ещё не назначена.
-- ------------------------------------------------------------
CREATE TABLE access_requests (
    id                 bigint GENERATED ALWAYS AS IDENTITY,
    request_number     varchar(20)  NOT NULL,
    purpose            varchar(80)  NOT NULL,
    justification      varchar(500) NOT NULL,
    status             varchar(16)  NOT NULL DEFAULT 'New',
    contour_id         bigint       NOT NULL,
    created_by_user_id bigint       NOT NULL,
    assignee_user_id   bigint       NULL,
    cancel_reason      varchar(300) NULL,
    created_at         timestamptz  NOT NULL DEFAULT now(),
    updated_at         timestamptz  NOT NULL DEFAULT now(),

    CONSTRAINT pk_access_requests PRIMARY KEY (id),
    CONSTRAINT ux_access_requests_number UNIQUE (request_number),

    CONSTRAINT ck_access_requests_number_format
        CHECK (request_number ~ '^VPN-[0-9]{4}-[0-9]{3}$'),
    CONSTRAINT ck_access_requests_purpose_length
        CHECK (char_length(btrim(purpose)) BETWEEN 5 AND 80),
    CONSTRAINT ck_access_requests_justification_length
        CHECK (char_length(btrim(justification)) BETWEEN 10 AND 500),
    CONSTRAINT ck_access_requests_status
        CHECK (status IN ('New', 'InProgress', 'Closed', 'Cancelled')),
    CONSTRAINT ck_access_requests_cancel_reason
        CHECK (
            status <> 'Cancelled'
            OR (
                cancel_reason IS NOT NULL
                AND char_length(btrim(cancel_reason)) BETWEEN 5 AND 300
            )
        ),
    CONSTRAINT ck_access_requests_dates
        CHECK (updated_at >= created_at),

    CONSTRAINT fk_access_requests_contour
        FOREIGN KEY (contour_id) REFERENCES network_contours (id),
    CONSTRAINT fk_access_requests_author
        FOREIGN KEY (created_by_user_id) REFERENCES users (id),
    CONSTRAINT fk_access_requests_assignee
        FOREIGN KEY (assignee_user_id) REFERENCES users (id),
    CONSTRAINT fk_access_requests_status
        FOREIGN KEY (status) REFERENCES statuses (code)
);

-- зачем: выборка пользователей по роли и JOIN со справочником ролей.
CREATE INDEX ix_users_role
    ON users (role);

-- зачем: фильтр «покажи только новые» и GROUP BY по статусу.
CREATE INDEX ix_access_requests_status
    ON access_requests (status);

-- зачем: JOIN со справочником и фильтр по выбранному контуру.
CREATE INDEX ix_access_requests_contour
    ON access_requests (contour_id);

-- зачем: список «мои заявки» для сотрудника.
CREATE INDEX ix_access_requests_created_by
    ON access_requests (created_by_user_id);

-- зачем: список «назначенные мне» для администратора ИБ.
CREATE INDEX ix_access_requests_assignee
    ON access_requests (assignee_user_id);

-- зачем: сортировка списка по дате создания без полного перебора.
CREATE INDEX ix_access_requests_created_at
    ON access_requests (created_at DESC);

COMMIT;
