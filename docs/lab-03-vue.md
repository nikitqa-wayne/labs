# ЛР3. Vue 3: каркас и три экрана

**Статус:** выполнено · **Отчёт:** [reports/lab-03.md](reports/lab-03.md)

## Цель

Поднять в репозитории клиент на Vue 3 + Vite (JavaScript) и показать три экрана: список заявок, создание заявки и вход. Сервер и база на этом шаге не нужны.

## Что сделано

1. Создан проект `frontend/` на Vue 3 + Vite, без TypeScript, Pinia и axios.
2. В `vite.config.js` задан порт `5173` и прокси `/api` на `http://localhost:5000`.
3. Экран списка показывает таблицу с четырьмя тестовыми заявками: `v-for`, `:key="item.id"`, статусы `New`, `InProgress`, `Closed`, `Cancelled`.
4. Экран создания содержит `<form>` и три поля с подписями: `purpose`, `contourId`, `justification`.
5. Экран входа содержит логин, пароль и кнопку. Это заготовка без авторизации.
6. Экраны переключались через `ref('list')` и `v-if`; на ЛР4 это заменено на `vue-router`.
7. Использована семантика: `<main>`, `<form>`, `<label>`, `<table>`, `<th scope="col">`.
8. Команды запуска записаны в корневой `README.md`.

## Файлы на момент ЛР3

```text
frontend/
├── package.json
├── package-lock.json
├── index.html
├── vite.config.js
├── public/
│   └── favicon.svg
└── src/
    ├── main.js
    ├── App.vue          # три экрана через v-if
    └── assets/
        └── main.css
```

На ЛР4 `App.vue` разложен на `AppHeader`, `RouterView` и три страницы. Сейчас актуальная структура описана в [lab-04-router.md](lab-04-router.md).

## Экраны

| Экран | Что есть |
|-------|----------|
| Список | Таблица, четыре тестовые заявки, статусы |
| Создание | `form`, поля `purpose`, `contourId`, `justification`, `autofocus` на первом поле |
| Вход | Логин, пароль, подписи и кнопка |

Поля названы по контракту ЛР2, а не `title` / `siteId` / `description` из примеров методички.

## Запуск

```bash
cd frontend
npm install
npm run dev
```

Открыть `http://localhost:5173`.

## Связь со следующими работами

- **ЛР4:** экраны вынесены в `pages/`, шапка — в `AppHeader`, таблица — в `TicketTable`, добавлены маршруты.
- **ЛР5:** форма на `/new` добавляет заявку в общий `ticketsStore.js`.
- **ЛР6:** список начнёт загружаться с сервера вместо тестового массива.
