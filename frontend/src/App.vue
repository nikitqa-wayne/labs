<script setup>
import { RouterView } from 'vue-router'
import AppHeader from './components/AppHeader.vue'
</script>

<template>
  <div class="app-shell">
    <AppHeader />

    <RouterView />

    <footer class="app-footer">
      <span>ЛР12 · сквозная сборка</span>
      <span>Vue + ASP.NET Core + PostgreSQL</span>
    </footer>
  </div>
</template>

<style scoped>
.app-shell {
  display: flex;
  flex-direction: column;
  min-height: 100vh;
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
</style>
