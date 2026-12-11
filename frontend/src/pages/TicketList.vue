<script setup>
import { RouterLink } from 'vue-router'
import TicketTable from '../components/TicketTable.vue'
import { items } from '../ticketsStore.js'
</script>

<template>
  <main class="screen">
    <div class="screen-head">
      <div>
        <p class="eyebrow">Реестр заявок</p>
        <h1>Список заявок</h1>
        <p class="lead">
          Демонстрационные данные клиента. Сервер и база появятся в следующих
          лабораторных работах.
        </p>
      </div>
      <RouterLink to="/new" class="btn btn-primary">+ Новая заявка</RouterLink>
    </div>

    <section class="panel" aria-labelledby="requests-title">
      <div class="panel-head">
        <h2 id="requests-title">Все заявки</h2>
        <span class="counter">Всего: {{ items.length }}</span>
      </div>

      <TicketTable :items="items" />
    </section>

    <p class="note">
      Таблица получает массив через <code>props</code>, единственный источник —
      <code>src/ticketsStore.js</code>. Поля <code>requestNumber</code>,
      <code>purpose</code>, <code>contourId</code> и <code>status</code> совпадают
      с контрактом API из ЛР2.
    </p>
  </main>
</template>
