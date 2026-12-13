<script setup>
import { computed } from 'vue'
import { RouterLink, useRouter } from 'vue-router'
import { logout, session } from '../authStore.js'

const router = useRouter()

const roleLabels = {
  Employee: 'Сотрудник',
  SecurityAdmin: 'Администратор ИБ',
  SecurityHead: 'Начальник отдела ИБ',
}

const isAuthenticated = computed(() => Boolean(session.value?.token))
const canCreate = computed(() => session.value?.user?.role === 'Employee')
const roleLabel = computed(
  () => roleLabels[session.value?.user?.role] || session.value?.user?.role,
)

function onLogout() {
  logout()
  router.push('/login')
}
</script>

<template>
  <header class="app-header">
    <div class="brand">
      <span class="brand-mark" aria-hidden="true">VPN</span>
      <div>
        <p class="brand-title">Управление доступом</p>
        <p class="brand-subtitle">Заявки на удалённый доступ</p>
      </div>
    </div>

    <nav class="app-nav" aria-label="Основная навигация">
      <RouterLink to="/" class="nav-link" exact-active-class="is-active">
        Список
      </RouterLink>
      <RouterLink
        v-if="canCreate"
        to="/new"
        class="nav-link"
        exact-active-class="is-active"
      >
        Создать
      </RouterLink>
      <RouterLink
        v-if="!isAuthenticated"
        to="/login"
        class="nav-link"
        exact-active-class="is-active"
      >
        Вход
      </RouterLink>
    </nav>

    <div v-if="isAuthenticated" class="auth-box">
      <span class="user-chip">
        <strong>{{ session.user.fullName }}</strong>
        <span>{{ roleLabel }}</span>
      </span>
      <button class="logout-button" type="button" @click="onLogout">
        Выйти
      </button>
    </div>
  </header>
</template>

<style scoped>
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

.nav-link {
  padding: 9px 16px;
  color: var(--muted);
  font-size: 14px;
  font-weight: 700;
  text-decoration: none;
  border-radius: 8px;
  transition: background 0.15s ease, color 0.15s ease, box-shadow 0.15s ease;
}

.nav-link:hover {
  color: var(--text);
  background: #fff;
}

.nav-link.is-active {
  color: var(--accent);
  background: #fff;
  box-shadow: 0 1px 4px rgba(15, 27, 45, 0.12);
}

.auth-box {
  display: flex;
  align-items: center;
  gap: 10px;
}

.user-chip {
  display: flex;
  flex-direction: column;
  gap: 2px;
  padding: 6px 10px;
  color: var(--text);
  font-size: 12px;
  line-height: 1.25;
  background: var(--surface-soft);
  border: 1px solid var(--border);
  border-radius: 9px;
}

.user-chip strong {
  max-width: 180px;
  overflow: hidden;
  font-size: 12px;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.user-chip span {
  color: var(--muted);
  font-size: 11px;
}

.logout-button {
  padding: 8px 10px;
  color: var(--muted);
  font-size: 12px;
  font-weight: 700;
  background: #fff;
  border: 1px solid var(--border-strong);
  border-radius: 8px;
}

.logout-button:hover {
  color: var(--accent);
  border-color: var(--accent);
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

  .nav-link {
    flex: 1;
    padding: 9px 8px;
    text-align: center;
  }

  .auth-box {
    justify-content: space-between;
  }
}
</style>
