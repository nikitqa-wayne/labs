<script setup>
import { ref } from 'vue'
import { useRouter, RouterLink } from 'vue-router'
import { createTicket, getApiErrorMessage } from '../api/tickets.js'
import { addItem } from '../ticketsStore.js'

const router = useRouter()

const form = ref({
  purpose: '',
  contourId: '',
  justification: '',
})

const errors = ref({
  purpose: '',
  contourId: '',
  justification: '',
})

const isSubmitting = ref(false)
const submitError = ref('')

function validate() {
  const purpose = form.value.purpose.trim()
  const justification = form.value.justification.trim()
  const contourId = Number(form.value.contourId)

  const nextErrors = {
    purpose: '',
    contourId: '',
    justification: '',
  }

  if (purpose.length < 5 || purpose.length > 80) {
    nextErrors.purpose = 'Цель: от 5 до 80 символов.'
  }

  if (!Number.isInteger(contourId) || contourId <= 0) {
    nextErrors.contourId = 'Контур: целое число больше нуля.'
  }

  if (justification.length < 10 || justification.length > 500) {
    nextErrors.justification = 'Обоснование: от 10 до 500 символов.'
  }

  errors.value = nextErrors

  if (nextErrors.purpose || nextErrors.contourId || nextErrors.justification) {
    return null
  }

  return { purpose, contourId, justification }
}

async function onCreate() {
  if (isSubmitting.value) {
    return
  }

  const data = validate()
  if (!data) {
    return
  }

  isSubmitting.value = true
  submitError.value = ''

  try {
    const created = await createTicket(data)
    addItem(created)
    form.value = { purpose: '', contourId: '', justification: '' }
    errors.value = { purpose: '', contourId: '', justification: '' }
    router.push('/')
  } catch (error) {
    submitError.value = getApiErrorMessage(error)
  } finally {
    isSubmitting.value = false
  }
}
</script>

<template>
  <main class="screen">
    <div class="screen-head">
      <div>
        <p class="eyebrow">Новая запись</p>
        <h1>Создание заявки</h1>
        <p class="lead">
          Форма проверяет поля на клиенте, затем вызывает
          <code>createTicket()</code>. Пока идёт запрос, кнопка заблокирована,
          поэтому повторный клик не создаст дубликат.
        </p>
      </div>
    </div>

    <section class="panel form-panel" aria-labelledby="create-title">
      <h2 id="create-title">Заявка на доступ</h2>

      <form
        class="request-form"
        novalidate
        :aria-busy="isSubmitting"
        @submit.prevent="onCreate"
      >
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
            :class="{ 'is-invalid': errors.purpose }"
            :aria-invalid="Boolean(errors.purpose)"
            :aria-describedby="errors.purpose ? 'purpose-error' : undefined"
          />
          <p v-if="errors.purpose" id="purpose-error" class="field-error" role="alert">
            {{ errors.purpose }}
          </p>
        </div>

        <div class="field">
          <label for="contourId">
            Номер сетевого контура
            <span class="field-hint">число из справочника</span>
          </label>
          <input
            id="contourId"
            v-model.number="form.contourId"
            name="contourId"
            type="number"
            min="1"
            placeholder="2"
            :class="{ 'is-invalid': errors.contourId }"
            :aria-invalid="Boolean(errors.contourId)"
            :aria-describedby="errors.contourId ? 'contourId-error' : undefined"
          />
          <p
            v-if="errors.contourId"
            id="contourId-error"
            class="field-error"
            role="alert"
          >
            {{ errors.contourId }}
          </p>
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
            :class="{ 'is-invalid': errors.justification }"
            :aria-invalid="Boolean(errors.justification)"
            :aria-describedby="errors.justification ? 'justification-error' : undefined"
          ></textarea>
          <p
            v-if="errors.justification"
            id="justification-error"
            class="field-error"
            role="alert"
          >
            {{ errors.justification }}
          </p>
        </div>

        <p v-if="submitError" class="form-message form-message--error" role="alert">
          {{ submitError }}
        </p>

        <div class="form-actions">
          <button class="btn btn-primary" type="submit" :disabled="isSubmitting">
            {{ isSubmitting ? 'Создаём…' : 'Создать' }}
          </button>
          <RouterLink to="/" class="btn btn-ghost">Отмена</RouterLink>
        </div>
      </form>
    </section>
  </main>
</template>
