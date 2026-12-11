<script setup>
import { ref } from 'vue'
import { RouterLink } from 'vue-router'

const form = ref({
  purpose: '',
  contourId: '',
  justification: '',
})

const message = ref('')

function handleCreate() {
  message.value = 'Форма готова. Сохранение и проверка полей появятся в ЛР5.'
}
</script>

<template>
  <main class="screen">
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
          <RouterLink to="/" class="btn btn-ghost">Отмена</RouterLink>
        </div>

        <p v-if="message" class="form-message" role="status">{{ message }}</p>
      </form>
    </section>
  </main>
</template>
