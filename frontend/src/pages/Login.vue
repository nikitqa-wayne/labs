<script setup>
import { ref } from 'vue'
import { RouterLink } from 'vue-router'

const message = ref('')

function handleLogin() {
  message.value = 'Вход появится в ЛР11. Сейчас это только экран.'
}
</script>

<template>
  <main class="screen">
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

        <p v-if="message" class="form-message" role="status">{{ message }}</p>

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
</style>
