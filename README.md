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
| Сервер | ASP.NET Core Web API | `5000` |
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
| ЛР4 | Vue: компоненты и маршруты | `vue-router`, страницы, `AppHeader`, `TicketTable`, общий `ticketsStore.js` | Готово |
| ЛР5+ | Форма, список, API, сервер и база | Появятся в следующих работах | В плане |

## Структура репозитория

```text
.
|-- README.md
|-- .gitignore
|-- docs/
|   |-- project-proposal.md        # ЛР1: заявка на тему
|   |-- lab-01-requirements.md     # ЛР1: техническое задание и три критерия
|   |-- architecture.md            # ЛР2: три узла и две связи
|   |-- data-model.md              # ЛР2: ER-модель, ключи, 3НФ, статусы
|   |-- api-contract.md            # ЛР2: HTTP-контракт Vue ↔ ASP.NET Core
|   |-- requirements-matrix.md     # ЛР2: требование → поле → запрос → проверка
|   `-- reports/
|       |-- lab-02.md              # ЛР2: отчёт
|       |-- lab-03.md              # ЛР3: отчёт
|       |-- lab-04.md              # ЛР4: отчёт
|       `-- img/                   # скриншоты экранов
`-- frontend/
    |-- package.json
    |-- package-lock.json
    |-- index.html
    |-- vite.config.js
    |-- public/
    |   `-- favicon.svg
    `-- src/
        |-- main.js
        |-- App.vue
        |-- router.js
        |-- ticketsStore.js
        |-- assets/
        |   `-- main.css
        |-- components/
        |   |-- AppHeader.vue
        |   `-- TicketTable.vue
        `-- pages/
            |-- TicketList.vue
            |-- TicketNew.vue
            `-- Login.vue
```

`frontend/` — клиент. Папка `backend/` появится на ЛР7–ЛР8.

## Запуск клиента

Нужен Node.js LTS.

```bash
cd frontend
npm install
npm run dev
```

Открыть адрес, который напечатает Vite, обычно `http://localhost:5173`.

Сборка production-версии:

```bash
cd frontend
npm run build
```

## Маршруты и экраны

| Адрес | Компонент | Что видно |
|-------|-----------|-----------|
| `http://localhost:5173/` | `pages/TicketList.vue` | Таблица с четырьмя тестовыми заявками |
| `http://localhost:5173/new` | `pages/TicketNew.vue` | Форма создания: `purpose`, `contourId`, `justification` |
| `http://localhost:5173/login` | `pages/Login.vue` | Логин, пароль и кнопка входа |

Меню собрано из `RouterLink`. `AppHeader` находится в `App.vue` снаружи `RouterView`, поэтому шапка остаётся на всех маршрутах. Кнопок с `v-if` для переключения экранов больше нет.

`/new` — это маршрут Vue, а не HTTP-запрос. Запрос `POST /api/access-requests` появится в следующих работах.

## Компоненты и данные

| Файл | Роль |
|------|------|
| `components/AppHeader.vue` | Шапка и меню из `RouterLink` |
| `components/TicketTable.vue` | Таблица; получает массив через обязательный prop `items` |
| `pages/TicketList.vue` | Страница списка; передаёт `items` в таблицу |
| `pages/TicketNew.vue` | Страница создания; форма из ЛР3 |
| `pages/Login.vue` | Страница входа; заготовка без авторизации |
| `ticketsStore.js` | Единственный общий массив тестовых заявок |

Таблица не хранит собственную копию массива: она рисует то, что получила через `props`. После F5 данные сбрасываются к тестовым — это ожидаемо до появления сервера.

## Документы ЛР2

| Документ | Что внутри |
|----------|------------|
| [architecture.md](docs/architecture.md) | Схема «Vue `:5173` → ASP.NET Core `:5000` → PostgreSQL `:5432`», две стрелки, пример запроса |
| [data-model.md](docs/data-model.md) | Три сущности, PK/FK, ER-диаграмма, проверка 3НФ, четыре статуса |
| [api-contract.md](docs/api-contract.md) | `GET`, `POST`, два разных `PATCH`, коды ответов, JSON-примеры |
| [requirements-matrix.md](docs/requirements-matrix.md) | Три критерия ЛР1 → поля → запросы; все ФТ и НФТ |

## Как читать проект

1. Начать с [project-proposal.md](docs/project-proposal.md) — что за система и почему такая граница.
2. Затем [lab-01-requirements.md](docs/lab-01-requirements.md) — роли, требования и три критерия приёмки.
3. [architecture.md](docs/architecture.md) — из каких узлов состоит система.
4. [data-model.md](docs/data-model.md) — какие сущности и поля хранятся.
5. [api-contract.md](docs/api-contract.md) — какими запросами клиент работает с сервером.
6. [requirements-matrix.md](docs/requirements-matrix.md) — как требования связаны с моделью и API.
7. [frontend/src/router.js](frontend/src/router.js) — три маршрута клиента.
8. [frontend/src/App.vue](frontend/src/App.vue) — `AppHeader` и `RouterView`.

## Воспроизводимый запуск

Клонировать репозиторий, выполнить `cd frontend`, `npm install`, `npm run dev` — три адреса открываются на `http://localhost:5173`. Сервер и база на ЛР4 не нужны: API и PostgreSQL появятся в ЛР7–ЛР10.

## Что дальше

- **ЛР5:** форма и список в памяти: добавление заявки и проверка полей.
- **ЛР6:** клиент API: загрузка списка с сервера вместо тестового массива.
- **ЛР7–ЛР8:** ASP.NET Core Web API, контроллеры и валидация.
- **ЛР9–ЛР10:** PostgreSQL, SQL, EF Core и миграции по `data-model.md`.
- **ЛР11:** аутентификация и роли `Employee`, `SecurityAdmin`, `SecurityHead`.

Имена полей и путей из ЛР2 не меняются: по ним уже написаны документы и клиент.
