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
| ЛР4 | Vue: компоненты и маршруты | `vue-router`, страницы, `AppHeader`, `TicketTable`, общий store | Готово |
| ЛР5 | Vue: форма и список в памяти | Валидация формы, добавление заявки, F5-сброс | Готово |
| ЛР6 | Vue: клиент API и mock | `getTickets` / `createTicket`, четыре состояния списка, 400/500/нет связи | Готово |
| ЛР7+ | ASP.NET Core, PostgreSQL, вход | Появятся в следующих работах | В плане |

## Структура репозитория

```text
.
|-- README.md
|-- .gitignore
|-- docs/
|   |-- project-proposal.md        # ЛР1: заявка на тему
|   |-- lab-01-requirements.md     # ЛР1: ТЗ и три критерия
|   |-- architecture.md            # ЛР2: три узла и две связи
|   |-- data-model.md              # ЛР2: ER-модель, ключи, 3НФ, статусы
|   |-- api-contract.md            # ЛР2: HTTP-контракт Vue ↔ ASP.NET Core
|   |-- requirements-matrix.md     # ЛР2: требование → поле → запрос → проверка
|   |-- lab-03-vue.md              # ЛР3: каркас и три экрана
|   |-- lab-04-router.md           # ЛР4: компоненты и маршруты
|   |-- lab-05-form.md             # ЛР5: форма и список в памяти
|   |-- lab-06-api.md              # ЛР6: API-модуль, mock, состояния
|   `-- reports/
|       |-- lab-02.md
|       |-- lab-03.md
|       |-- lab-04.md
|       |-- lab-05.md
|       |-- lab-06.md
|       `-- img/
`-- frontend/
    |-- .env.example               # в Git; .env — локально и не в Git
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
        |-- api/
        |   |-- tickets.js
        |   `-- mockTickets.js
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

```powershell
cd frontend
Copy-Item .env.example .env
npm install
npm run dev
```

В bash вместо `Copy-Item`:

```bash
cp .env.example .env
```

Открыть адрес, который напечатает Vite, обычно `http://localhost:5173`.

`.env` хранится локально и не коммитится. В Git есть только `.env.example` без секретов.

Сборка:

```bash
cd frontend
npm run build
```

## Маршруты и экраны

| Адрес | Компонент | Что видно |
|-------|-----------|-----------|
| `http://localhost:5173/` | `pages/TicketList.vue` | Список: загрузка / пусто / данные / ошибка |
| `http://localhost:5173/new` | `pages/TicketNew.vue` | Форма создания с проверкой и отправкой |
| `http://localhost:5173/login` | `pages/Login.vue` | Логин, пароль и кнопка входа |

Меню собрано из `RouterLink`. `AppHeader` находится в `App.vue` снаружи `RouterView`, поэтому шапка остаётся на всех маршрутах.

`/new` — маршрут Vue, а не HTTP-запрос. Создание идёт через `createTicket()` в API-модуле.

## API и состояния

Адрес API задаётся в `.env`:

```dotenv
VITE_API_BASE_URL=http://localhost:5000
VITE_USE_MOCK=true
```

| Функция | Назначение |
|---------|------------|
| `getTickets()` | Получить список заявок |
| `createTicket(body)` | Создать заявку и вернуть запись с `id`, `requestNumber`, `status` |
| `getApiErrorMessage(error)` | Превратить ошибку в понятный текст |

Пока `VITE_USE_MOCK=true`, данные формирует `src/api/mockTickets.js` с задержкой 500 мс. Страницы не импортируют mock напрямую — только функции API-модуля.

Список имеет четыре взаимоисключающих состояния:

| Состояние | Что видно |
|-----------|-----------|
| `loading` | «Загрузка…» и спиннер |
| `empty` | «Записей пока нет» |
| `data` | Таблица заявок |
| `error` | Сообщение об ошибке и кнопка «Повторить» |

Форма блокирует кнопку на время запроса: `disabled`, текст «Создаём…». Повторный клик не создаёт дубликат. После ошибки кнопка снова активна, поля остаются заполненными.

Ошибки различаются:

| Случай | Текст |
|--------|-------|
| `400` | «Проверьте поля: сервер отклонил данные.» |
| `500` | «Сервер не смог обработать запрос. Попробуйте позже.» |
| Нет связи | «Нет связи с сервером. Проверьте, что приложение запущено.» |

`400` и `500` — ответы сервера, они обрабатываются через `response.ok`. В `catch` попадает отсутствие ответа.

Для демонстрации mock:

- `/?empty=1` — пустой список;
- `/?force500=1` — ошибка 500 у списка;
- `/new?force500=1` — ошибка 500 при создании;
- `/new?real=1` — отключить mock и проверить реальный `fetch`.

## Компоненты и данные

| Файл | Роль |
|------|------|
| `components/AppHeader.vue` | Шапка и меню из `RouterLink` |
| `components/TicketTable.vue` | Таблица; получает массив через обязательный prop `items` |
| `pages/TicketList.vue` | Загружает список через `getTickets`, показывает одно из четырёх состояний |
| `pages/TicketNew.vue` | Проверяет поля, вызывает `createTicket`, блокирует кнопку |
| `pages/Login.vue` | Страница входа; заготовка без авторизации |
| `ticketsStore.js` | Кэш `items`: `setItems` после загрузки, `addItem` после создания |
| `api/tickets.js` | `getTickets`, `createTicket`, обработка ошибок |
| `api/mockTickets.js` | Mock с задержкой 500 мс, списком, созданием и ответами 400/500 |

Таблица не хранит собственную копию массива: она рисует то, что получила через `props`.

## Документы по лабораторным

| ЛР | Документы и отчёт | Что внутри |
|----|-------------------|------------|
| ЛР1 | [project-proposal.md](docs/project-proposal.md), [lab-01-requirements.md](docs/lab-01-requirements.md) | Тема, заказчик, роли, требования, три критерия |
| ЛР2 | [architecture.md](docs/architecture.md), [data-model.md](docs/data-model.md), [api-contract.md](docs/api-contract.md), [requirements-matrix.md](docs/requirements-matrix.md) | Три узла, ER-модель, 3НФ, HTTP-контракт, матрица |
| ЛР3 | [lab-03-vue.md](docs/lab-03-vue.md), [отчёт](docs/reports/lab-03.md) | Каркас Vue 3, три экрана, поля из ЛР2 |
| ЛР4 | [lab-04-router.md](docs/lab-04-router.md), [отчёт](docs/reports/lab-04.md) | Маршруты, компоненты, props, общий store |
| ЛР5 | [lab-05-form.md](docs/lab-05-form.md), [отчёт](docs/reports/lab-05.md) | Валидация, добавление в память, успех/отказ/F5 |
| ЛР6 | [lab-06-api.md](docs/lab-06-api.md), [отчёт](docs/reports/lab-06.md) | API-модуль, mock, четыре состояния, 400/500/нет связи |

## Как читать проект

1. Начать с [project-proposal.md](docs/project-proposal.md) — что за система и почему такая граница.
2. Затем [lab-01-requirements.md](docs/lab-01-requirements.md) — роли, требования и три критерия приёмки.
3. [architecture.md](docs/architecture.md) — из каких узлов состоит система.
4. [data-model.md](docs/data-model.md) — какие сущности и поля хранятся.
5. [api-contract.md](docs/api-contract.md) — какими запросами клиент работает с сервером.
6. [requirements-matrix.md](docs/requirements-matrix.md) — как требования связаны с моделью и API.
7. [lab-03-vue.md](docs/lab-03-vue.md), [lab-04-router.md](docs/lab-04-router.md), [lab-05-form.md](docs/lab-05-form.md) — как устроен клиент.
8. [lab-06-api.md](docs/lab-06-api.md) — API-модуль, mock и состояния интерфейса.
9. [frontend/src/api/tickets.js](frontend/src/api/tickets.js) и [frontend/src/router.js](frontend/src/router.js) — источник данных и маршруты.

## Воспроизводимый запуск

Клонировать репозиторий, скопировать `.env.example` в `.env`, выполнить `cd frontend`, `npm install`, `npm run dev`. Открываются три адреса на `http://localhost:5173`. Пока `VITE_USE_MOCK=true`, клиент работает без сервера: список и создание идут через mock. Для проверки реального `fetch` открыть `/new?real=1`; без запущенного API появится сообщение «Нет связи с сервером».

## Что дальше

- **ЛР7–ЛР8:** ASP.NET Core Web API по контракту ЛР2.
- **ЛР9–ЛР10:** PostgreSQL, SQL, EF Core и миграции.
- **ЛР11:** аутентификация и роли `Employee`, `SecurityAdmin`, `SecurityHead`.
- **ЛР12:** отключить mock и подключить клиент к реальному API.

Имена полей и путей из ЛР2 не меняются: по ним уже написаны документы и клиент.
