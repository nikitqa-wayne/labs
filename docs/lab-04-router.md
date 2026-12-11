# ЛР4. Vue: компоненты и маршруты

**Статус:** выполнено · **Отчёт:** [reports/lab-04.md](reports/lab-04.md)

## Цель

Разложить каркас ЛР3 на компоненты и страницы, подключить `vue-router` и получить три адреса: `/`, `/new`, `/login`. Шапка должна оставаться на всех страницах, таблица — получать данные через `props`, массив — лежать в одном модуле.

## Маршруты

| Адрес | Компонент | Что открывается |
|-------|-----------|-----------------|
| `/` | `pages/TicketList.vue` | Список заявок |
| `/new` | `pages/TicketNew.vue` | Форма создания |
| `/login` | `pages/Login.vue` | Экран входа |

Маршруты описаны в `src/router.js` через `createRouter` и `createWebHistory`. В `src/main.js` добавлено `app.use(router)`. Неизвестный адрес перенаправляется на `/`.

`/new` — это маршрут Vue, а не HTTP-запрос. Запрос `POST /api/access-requests` появится позже.

## Компоненты

| Файл | Роль |
|------|------|
| `components/AppHeader.vue` | Шапка и меню из `RouterLink` |
| `components/TicketTable.vue` | Таблица; обязательный prop `items` |
| `pages/TicketList.vue` | Страница списка; передаёт `items` в таблицу |
| `pages/TicketNew.vue` | Страница создания |
| `pages/Login.vue` | Страница входа |

`TicketTable` не хранит собственную копию массива и не создаёт `ref([...props.items])`. Он рисует то, что получил через `props`.

## Где лежат данные

Единственный массив тестовых заявок — `src/ticketsStore.js`:

```js
export const items = ref([
  { id: 1, requestNumber: 'VPN-2026-001', purpose: '…', contourId: 2, status: 'New' },
  // …
])
```

`TicketList.vue` импортирует `items` и передаёт его в таблицу:

```html
<TicketTable :items="items" />
```

После F5 модуль создаётся заново, поэтому данные возвращаются к тестовым. Это ожидаемо до появления сервера и базы.

На ЛР6 массив перестал быть тестовой заготовкой: `TicketList` загружает его через `getTickets()`, а `ticketsStore.js` остаётся кэшем для таблицы и формы.

## Схема: шапка снаружи, страница внутри

```text
App.vue
├── AppHeader              ← виден на всех маршрутах
│   ├── RouterLink /
│   ├── RouterLink /new
│   └── RouterLink /login
└── RouterView             ← сюда подставляется страница
    ├── /      -> TicketList
    ├── /new   -> TicketNew
    └── /login -> Login
```

`AppHeader` не находится внутри страниц, поэтому меню не пропадает при переходе и не дублируется в трёх файлах.

## Проверка

- `npm run build` собирает проект.
- Прямой ввод `/`, `/new`, `/login` открывает нужную страницу.
- Шапка остаётся на всех адресах.
- В `TicketTable` нет своего массива.
- `node_modules` и `dist` не попадают в Git.

## Запуск

```bash
cd frontend
npm install
npm run dev
```

Открыть `http://localhost:5173`.
