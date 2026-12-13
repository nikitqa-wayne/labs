<script setup>
import { computed, onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import TicketTable from '../components/TicketTable.vue'
import { getTickets, getApiErrorMessage } from '../api/tickets.js'
import { session } from '../authStore.js'
import { items, setItems } from '../ticketsStore.js'

const screen = ref('loading')
const errorText = ref('')
const canCreate = computed(() => session.value?.user?.role === 'Employee')

async function loadTickets() {
  screen.value = 'loading'
  errorText.value = ''

  try {
    const data = await getTickets()
    setItems(data)
    screen.value = items.value.length === 0 ? 'empty' : 'data'
  } catch (error) {
    errorText.value = getApiErrorMessage(error)
    screen.value = 'error'
  }
}

onMounted(loadTickets)
</script>

<template>
  <main class="screen">
    <div class="screen-head">
      <div>
        <p class="eyebrow">Реестр заявок</p>
        <h1>Список заявок</h1>
        <p class="lead">
          Список приходит из API-модуля. В демо-режиме работает mock; с
          <code>?real=1</code> запрос уходит в ASP.NET Core с JWT.
        </p>
      </div>
      <RouterLink v-if="canCreate" to="/new" class="btn btn-primary">
        + Новая заявка
      </RouterLink>
      <RouterLink v-else to="/login" class="btn btn-primary">
        Войти
      </RouterLink>
    </div>

    <section class="panel" aria-labelledby="requests-title">
      <div class="panel-head">
        <h2 id="requests-title">Все заявки</h2>
        <span v-if="screen === 'data' || screen === 'empty'" class="counter">
          Всего: {{ items.length }}
        </span>
      </div>

      <div v-if="screen === 'loading'" class="state" role="status">
        <span class="spinner" aria-hidden="true"></span>
        <h3>Загрузка…</h3>
        <p class="state-note">Запрашиваем список заявок у сервера.</p>
      </div>

      <div v-else-if="screen === 'empty'" class="state">
        <h3>Записей пока нет</h3>
        <p class="state-note">
          Создайте первую заявку — она появится в этом списке.
        </p>
        <RouterLink v-if="canCreate" to="/new" class="btn btn-primary">
          Создать заявку
        </RouterLink>
        <RouterLink v-else to="/login" class="btn btn-primary">
          Войти
        </RouterLink>
      </div>

      <div v-else-if="screen === 'error'" class="state state-error" role="alert">
        <h3>Не удалось загрузить список</h3>
        <p class="state-note">{{ errorText }}</p>
        <button class="btn btn-ghost" type="button" @click="loadTickets">
          Повторить
        </button>
      </div>

      <TicketTable v-else :items="items" />
    </section>

    <p class="note">
      Список загружается через <code>getTickets()</code> из
      <code>src/api/tickets.js</code>. Без <code>?real=1</code> ответ формирует
      <code>mockTickets.js</code>; с <code>?real=1</code> запрос идёт в ASP.NET
      Core с JWT. После ЛР12 mock будет отключён.
    </p>
  </main>
</template>

<style scoped>
.state {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 10px;
  padding: 56px 24px;
  text-align: center;
}

.state h3 {
  font-size: 18px;
}

.state-note {
  max-width: 460px;
  color: var(--muted);
}

.state .btn {
  margin-top: 8px;
}

.state-error h3 {
  color: #b91c1c;
}

.spinner {
  width: 28px;
  height: 28px;
  border: 3px solid #dbeafe;
  border-top-color: var(--accent);
  border-radius: 50%;
  animation: spin 0.8s linear infinite;
}

@keyframes spin {
  to {
    transform: rotate(360deg);
  }
}

@media (prefers-reduced-motion: reduce) {
  .spinner {
    animation: none;
  }
}
</style>
