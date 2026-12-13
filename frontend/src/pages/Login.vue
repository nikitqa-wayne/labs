<script setup>
import { ref } from 'vue'
import { RouterLink, useRoute, useRouter } from 'vue-router'
import { getAuthErrorMessage, login } from '../api/auth.js'
import { setSession } from '../authStore.js'

const route = useRoute()
const router = useRouter()

const form = ref({
  login: '',
  password: '',
})

const errorText = ref('')
const isSubmitting = ref(false)

async function onSubmit() {
  if (isSubmitting.value) {
    return
  }

  const loginValue = form.value.login.trim()
  if (!loginValue || !form.value.password) {
    errorText.value = 'Введите логин и пароль.'
    return
  }

  isSubmitting.value = true
  errorText.value = ''

  try {
    const data = await login(loginValue, form.value.password)
    setSession(data)

    const redirect =
      typeof route.query.redirect === 'string' ? route.query.redirect : '/'
    router.push(redirect)
  } catch (error) {
    errorText.value = getAuthErrorMessage(error)
  } finally {
    isSubmitting.value = false
  }
}
</script>

<template>
  <main class="screen">
    <div class="screen-head">
      <div>
        <p class="eyebrow">Служебный вход</p>
        <h1>Вход в систему</h1>
        <p class="lead">
          Вход выдаёт JWT. Сервер проверяет токен и роль при каждом запросе,
          поэтому скрытая кнопка не заменяет проверку прав.
        </p>
      </div>
    </div>

    <section class="panel login-panel" aria-labelledby="login-title">
      <h2 id="login-title">Логин и пароль</h2>

      <form class="request-form" @submit.prevent="onSubmit">
        <div class="field">
          <label for="login">Логин</label>
          <input
            id="login"
            v-model="form.login"
            name="login"
            type="text"
            autocomplete="username"
            autofocus
            placeholder="i.petrov"
          />
        </div>

        <div class="field">
          <label for="password">Пароль</label>
          <input
            id="password"
            v-model="form.password"
            name="password"
            type="password"
            autocomplete="current-password"
            placeholder="Введите пароль"
          />
        </div>

        <p v-if="errorText" class="form-message form-message--error" role="alert">
          {{ errorText }}
        </p>

        <button class="btn btn-primary btn-block" type="submit" :disabled="isSubmitting">
          {{ isSubmitting ? 'Входим…' : 'Войти' }}
        </button>

        <p class="login-hint">
          Учебные учётки: <code>i.petrov / Employee2026!</code> и
          <code>a.smirnova / Security2026!</code>.
        </p>

        <RouterLink to="/" class="back-link">← Вернуться к списку заявок</RouterLink>
      </form>
    </section>
  </main>
</template>

<style scoped>
.back-link {
  color: var(--muted);
  font-size: 13px;
  text-align: center;
  text-decoration: none;
}

.back-link:hover {
  color: var(--accent);
}

.login-hint {
  color: var(--muted);
  font-size: 12px;
  line-height: 1.55;
  text-align: center;
}

.login-hint code {
  padding: 2px 5px;
  color: #1e3a8a;
  background: #eef4ff;
  border-radius: 5px;
  white-space: nowrap;
}
</style>
