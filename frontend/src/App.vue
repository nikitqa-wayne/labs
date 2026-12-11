<script setup>
import { ref } from 'vue'

const screen = ref('list')
const createMessage = ref('')
const loginMessage = ref('')

const statusLabels = {
  New: 'Новая',
  InProgress: 'В обработке',
  Closed: 'Выполнено',
  Cancelled: 'Отклонено',
}

const items = ref([
  {
    id: 1,
    requestNumber: 'VPN-2026-001',
    purpose: 'Доступ к корпоративному контуру для работы из дома',
    contourId: 2,
    status: 'New',
  },
  {
    id: 2,
    requestNumber: 'VPN-2026-002',
    purpose: 'Настройка доступа к технологическому контуру',
    contourId: 4,
    status: 'InProgress',
  },
  {
    id: 3,
    requestNumber: 'VPN-2026-003',
    purpose: 'Проверка публичного сервиса в DMZ',
    contourId: 3,
    status: 'Closed',
  },
  {
    id: 4,
    requestNumber: 'VPN-2026-004',
    purpose: 'Доступ к корпоративному контуру для аудита',
    contourId: 2,
    status: 'Cancelled',
  },
])

const form = ref({
  purpose: '',
  contourId: '',
  justification: '',
})

function goTo(nextScreen) {
  screen.value = nextScreen
  createMessage.value = ''
  loginMessage.value = ''
}

function handleCreate() {
  createMessage.value = 'Форма готова. Сохранение и проверка полей появятся в ЛР5.'
}

function handleLogin() {
  loginMessage.value = 'Вход появится в ЛР11. Сейчас это только экран.'
}
</script>

<template>
  <div class="app-shell">
    <header class="app-header">
      <div class="brand">
        <span class="brand-mark" aria-hidden="true">VPN</span>
        <div>
          <p class="brand-title">Управление доступом</p>
          <p class="brand-subtitle">Заявки на удалённый доступ</p>
        </div>
      </div>

      <nav class="app-nav" aria-label="Основная навигация">
        <button
          type="button"
          :class="{ 'is-active': screen === 'list' }"
          :aria-current="screen === 'list' ? 'page' : undefined"
          @click="goTo('list')"
        >
          Список
        </button>
        <button
          type="button"
          :class="{ 'is-active': screen === 'new' }"
          :aria-current="screen === 'new' ? 'page' : undefined"
          @click="goTo('new')"
        >
          Создать
        </button>
        <button
          type="button"
          :class="{ 'is-active': screen === 'login' }"
          :aria-current="screen === 'login' ? 'page' : undefined"
          @click="goTo('login')"
        >
          Вход
        </button>
      </nav>
    </header>

    <main v-if="screen === 'list'" class="screen">
      <div class="screen-head">
        <div>
          <p class="eyebrow">Реестр заявок</p>
          <h1>Список заявок</h1>
          <p class="lead">
            Демонстрационные данные клиента. Сервер и база появятся в следующих
            лабораторных работах.
          </p>
        </div>
        <button class="btn btn-primary" type="button" @click="goTo('new')">
          + Новая заявка
        </button>
      </div>

      <section class="panel" aria-labelledby="requests-title">
        <div class="panel-head">
          <h2 id="requests-title">Все заявки</h2>
          <span class="counter">Всего: {{ items.length }}</span>
        </div>

        <div class="table-wrap">
          <table class="requests-table" aria-label="Список заявок на доступ">
            <thead>
              <tr>
                <th scope="col">Номер</th>
                <th scope="col">Цель доступа</th>
                <th scope="col">Контур</th>
                <th scope="col">Статус</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="item in items" :key="item.id">
                <td class="cell-number">{{ item.requestNumber }}</td>
                <td>{{ item.purpose }}</td>
                <td class="cell-contour">№ {{ item.contourId }}</td>
                <td>
                  <span :class="['status', 'status--' + item.status.toLowerCase()]">
                    {{ statusLabels[item.status] }}
                  </span>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
      </section>

      <p class="note">
        Поля <code>requestNumber</code>, <code>purpose</code>,
        <code>contourId</code> и <code>status</code> совпадают с контрактом API
        из ЛР2.
      </p>
    </main>

    <main v-else-if="screen === 'new'" class="screen">
      <div class="screen-head">
        <div>
          <p class="eyebrow">Новая запись</p>
          <h1>Создание заявки</h1>
          <p class="lead">
            Форма выглядит как будущая рабочая форма. Сохранение и проверка полей
            появятся в ЛР5.
          </p>
        </div>
      </div>

      <section class="panel form-panel" aria-labelledby="create-title">
        <h2 id="create-title">Заявка на доступ</h2>

        <form class="request-form" @submit.prevent="handleCreate">
          <div class="field">
            <label for="purpose">
              Цель доступа
              <span class="field-hint">5–80 символов</span>
            </label>
            <input
              id="purpose"
              v-model="form.purpose"
              name="purpose"
              type="text"
              autofocus
              placeholder="Например, доступ к корпоративному контуру для работы из дома"
            />
          </div>

          <div class="field">
            <label for="contourId">
              Номер сетевого контура
              <span class="field-hint">число из справочника</span>
            </label>
            <input
              id="contourId"
              v-model="form.contourId"
              name="contourId"
              type="number"
              min="1"
              placeholder="2"
            />
          </div>

          <div class="field">
            <label for="justification">
              Обоснование
              <span class="field-hint">10–500 символов</span>
            </label>
            <textarea
              id="justification"
              v-model="form.justification"
              name="justification"
              rows="5"
              placeholder="Почему нужен доступ и на какой срок"
            ></textarea>
          </div>

          <div class="form-actions">
            <button class="btn btn-primary" type="submit">Создать</button>
            <button class="btn btn-ghost" type="button" @click="goTo('list')">
              Отмена
            </button>
          </div>

          <p v-if="createMessage" class="form-message" role="status">
            {{ createMessage }}
          </p>
        </form>
      </section>
    </main>

    <main v-else class="screen">
      <div class="screen-head">
        <div>
          <p class="eyebrow">Служебный вход</p>
          <h1>Вход в систему</h1>
          <p class="lead">
            Заготовка экрана. Настоящая авторизация и роли появятся в ЛР11.
          </p>
        </div>
      </div>

      <section class="panel login-panel" aria-labelledby="login-title">
        <h2 id="login-title">Вход</h2>

        <form class="request-form" @submit.prevent="handleLogin">
          <div class="field">
            <label for="login">Логин</label>
            <input
              id="login"
              name="login"
              type="text"
              autocomplete="username"
              placeholder="ivanov"
            />
          </div>

          <div class="field">
            <label for="password">Пароль</label>
            <input
              id="password"
              name="password"
              type="password"
              autocomplete="current-password"
              placeholder="••••••••"
            />
          </div>

          <button class="btn btn-primary btn-block" type="submit">Войти</button>

          <p v-if="loginMessage" class="form-message" role="status">
            {{ loginMessage }}
          </p>
        </form>
      </section>
    </main>

    <footer class="app-footer">
      <span>ЛР3 · Vue 3 + Vite</span>
      <span>Клиент работает без сервера</span>
    </footer>
  </div>
</template>

<style scoped>
.app-shell {
  display: flex;
  flex-direction: column;
  min-height: 100vh;
}

.app-header {
  position: sticky;
  top: 0;
  z-index: 10;
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 24px;
  padding: 18px clamp(20px, 5vw, 64px);
  background: rgba(255, 255, 255, 0.92);
  border-bottom: 1px solid var(--border);
  backdrop-filter: blur(10px);
}

.brand {
  display: flex;
  align-items: center;
  gap: 14px;
}

.brand-mark {
  display: grid;
  place-items: center;
  width: 46px;
  height: 46px;
  border-radius: 14px;
  background: linear-gradient(135deg, #1d4ed8, #0ea5e9);
  color: #fff;
  font-size: 12px;
  font-weight: 800;
  letter-spacing: 0.08em;
}

.brand-title {
  font-size: 15px;
  font-weight: 700;
}

.brand-subtitle {
  margin-top: 2px;
  color: var(--muted);
  font-size: 12px;
}

.app-nav {
  display: flex;
  gap: 4px;
  padding: 5px;
  background: var(--surface-soft);
  border: 1px solid var(--border);
  border-radius: 12px;
}

.app-nav button {
  padding: 9px 16px;
  border: 0;
  border-radius: 8px;
  background: transparent;
  color: var(--muted);
  font-size: 14px;
  font-weight: 700;
  transition: background 0.15s ease, color 0.15s ease, box-shadow 0.15s ease;
}

.app-nav button:hover {
  color: var(--text);
  background: #fff;
}

.app-nav button.is-active {
  color: var(--accent);
  background: #fff;
  box-shadow: 0 1px 4px rgba(15, 27, 45, 0.12);
}

.screen {
  flex: 1;
  width: min(1120px, 100%);
  margin: 0 auto;
  padding: clamp(28px, 5vw, 54px) clamp(20px, 5vw, 40px) 64px;
}

.screen-head {
  display: flex;
  align-items: flex-end;
  justify-content: space-between;
  gap: 24px;
  margin-bottom: 24px;
}

.eyebrow {
  margin-bottom: 8px;
  color: var(--accent);
  font-size: 11px;
  font-weight: 800;
  letter-spacing: 0.12em;
  text-transform: uppercase;
}

h1 {
  font-size: clamp(28px, 4vw, 38px);
  line-height: 1.1;
  letter-spacing: -0.03em;
}

.lead {
  max-width: 640px;
  margin-top: 10px;
  color: var(--muted);
}

.btn {
  padding: 11px 18px;
  border: 1px solid transparent;
  border-radius: 10px;
  font-size: 14px;
  font-weight: 700;
  transition: background 0.15s ease, border-color 0.15s ease, color 0.15s ease,
    box-shadow 0.15s ease;
}

.btn-primary {
  background: var(--accent);
  color: #fff;
  box-shadow: 0 8px 18px rgba(29, 78, 216, 0.22);
}

.btn-primary:hover {
  background: var(--accent-dark);
}

.btn-ghost {
  background: #fff;
  border-color: var(--border-strong);
  color: var(--text);
}

.btn-ghost:hover {
  border-color: var(--accent);
  color: var(--accent);
}

.btn-block {
  width: 100%;
}

.panel {
  overflow: hidden;
  background: var(--surface);
  border: 1px solid var(--border);
  border-radius: var(--radius);
  box-shadow: var(--shadow);
}

.panel-head {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 16px;
  padding: 18px 22px;
  border-bottom: 1px solid var(--border);
}

.panel-head h2 {
  font-size: 16px;
}

.counter {
  padding: 4px 10px;
  color: var(--muted);
  font-size: 12px;
  background: var(--surface-soft);
  border: 1px solid var(--border);
  border-radius: 999px;
}

.table-wrap {
  overflow-x: auto;
}

.requests-table {
  width: 100%;
  min-width: 680px;
  border-collapse: collapse;
}

.requests-table th {
  padding: 12px 22px;
  color: var(--muted);
  font-size: 11px;
  font-weight: 800;
  letter-spacing: 0.08em;
  text-align: left;
  text-transform: uppercase;
  background: var(--surface-soft);
  border-bottom: 1px solid var(--border);
}

.requests-table td {
  padding: 16px 22px;
  vertical-align: top;
  border-bottom: 1px solid #edf2f8;
}

.requests-table tbody tr:last-child td {
  border-bottom: 0;
}

.requests-table tbody tr:hover {
  background: #f9fbff;
}

.cell-number {
  color: var(--accent);
  font-family: ui-monospace, SFMono-Regular, Consolas, monospace;
  font-size: 13px;
  font-weight: 700;
  white-space: nowrap;
}

.cell-contour {
  color: var(--muted);
  white-space: nowrap;
}

.status {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  padding: 5px 10px;
  font-size: 12px;
  font-weight: 700;
  white-space: nowrap;
  border: 1px solid transparent;
  border-radius: 999px;
}

.status::before {
  width: 6px;
  height: 6px;
  content: '';
  background: currentColor;
  border-radius: 50%;
}

.status--new {
  color: #1d4ed8;
  background: #dbeafe;
  border-color: #bfdbfe;
}

.status--inprogress {
  color: #a16207;
  background: #fef3c7;
  border-color: #fde68a;
}

.status--closed {
  color: #15803d;
  background: #dcfce7;
  border-color: #bbf7d0;
}

.status--cancelled {
  color: #b91c1c;
  background: #fee2e2;
  border-color: #fecaca;
}

.note {
  margin-top: 14px;
  color: var(--muted);
  font-size: 13px;
}

.note code {
  padding: 2px 6px;
  color: #1e3a8a;
  font-size: 12px;
  background: #eef4ff;
  border-radius: 6px;
}

.form-panel,
.login-panel {
  max-width: 720px;
  padding: 24px;
}

.login-panel {
  max-width: 480px;
}

.form-panel h2,
.login-panel h2 {
  margin-bottom: 18px;
  font-size: 17px;
}

.request-form {
  display: flex;
  flex-direction: column;
  gap: 18px;
}

.field {
  display: flex;
  flex-direction: column;
  gap: 7px;
}

.field label {
  font-size: 14px;
  font-weight: 700;
}

.field-hint {
  margin-left: 4px;
  color: var(--muted);
  font-size: 12px;
  font-weight: 400;
}

.field input,
.field textarea {
  width: 100%;
  padding: 11px 13px;
  color: var(--text);
  background: #fff;
  border: 1px solid var(--border-strong);
  border-radius: 10px;
  transition: border-color 0.15s ease, box-shadow 0.15s ease;
}

.field input::placeholder,
.field textarea::placeholder {
  color: #93a3b8;
}

.field input:focus,
.field textarea:focus {
  border-color: var(--accent);
  outline: none;
  box-shadow: 0 0 0 3px rgba(29, 78, 216, 0.12);
}

.field textarea {
  min-height: 120px;
  resize: vertical;
}

.form-actions {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
  padding-top: 4px;
}

.form-message {
  margin-top: 4px;
  padding: 12px 14px;
  color: #1e3a8a;
  font-size: 14px;
  background: var(--accent-soft);
  border: 1px solid #c7d9ff;
  border-radius: 10px;
}

.app-footer {
  display: flex;
  flex-wrap: wrap;
  justify-content: space-between;
  gap: 12px;
  padding: 20px clamp(20px, 5vw, 64px);
  color: var(--muted);
  font-size: 12px;
  background: rgba(255, 255, 255, 0.6);
  border-top: 1px solid var(--border);
}

@media (max-width: 760px) {
  .app-header {
    flex-direction: column;
    align-items: stretch;
    gap: 14px;
  }

  .app-nav {
    justify-content: space-between;
  }

  .app-nav button {
    flex: 1;
    padding: 9px 8px;
  }

  .screen-head {
    flex-direction: column;
    align-items: stretch;
  }

  .screen-head .btn {
    width: 100%;
  }

  .form-panel,
  .login-panel {
    padding: 18px;
  }

  .requests-table th,
  .requests-table td {
    padding: 12px 14px;
  }
}

@media (prefers-reduced-motion: reduce) {
  * {
    transition: none !important;
  }
}
</style>
