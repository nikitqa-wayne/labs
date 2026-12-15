<script setup>
const props = defineProps({
  items: {
    type: Array,
    required: true,
  },
  users: {
    type: Array,
    default: () => [],
  },
  currentUserId: {
    type: Number,
    default: null,
  },
  currentRole: {
    type: String,
    default: '',
  },
})

const emit = defineEmits(['assign', 'status'])

function isAssignedToMe(item) {
  return item.assigneeUserId === props.currentUserId
}

function onAssigneeChange(item, event) {
  const value = Number(event.target.value)
  if (Number.isInteger(value) && value > 0) {
    emit('assign', { id: item.id, assigneeUserId: value })
  }
}

function setStatus(item, status) {
  emit('status', { id: item.id, status })
}

function userName(id) {
  return props.users.find((user) => user.id === id)?.fullName || `ID ${id}`
}

const statusLabels = {
  New: 'Новая',
  InProgress: 'В обработке',
  Closed: 'Выполнено',
  Cancelled: 'Отклонено',
}
</script>

<template>
  <div class="table-wrap">
    <table class="requests-table" aria-label="Список заявок на доступ">
      <thead>
        <tr>
          <th scope="col">Номер</th>
          <th scope="col">Цель доступа</th>
          <th scope="col">Обоснование</th>
          <th scope="col">Контур</th>
          <th scope="col">Статус</th>
          <th scope="col">Действия</th>
        </tr>
      </thead>
      <tbody>
        <tr v-if="items.length === 0">
          <td colspan="6" class="empty">Заявок пока нет</td>
        </tr>
        <tr v-for="item in items" :key="item.id">
          <td class="cell-number">
            <span class="cell-id">id {{ item.id }}</span>
            {{ item.requestNumber }}
          </td>
          <td>{{ item.purpose }}</td>
          <td class="cell-justification">{{ item.justification }}</td>
          <td class="cell-contour">№ {{ item.contourId }}</td>
          <td>
            <span :class="['status', 'status--' + item.status.toLowerCase()]">
              {{ statusLabels[item.status] }}
            </span>
          </td>
          <td class="cell-actions">
            <template v-if="currentRole === 'SecurityAdmin'">
              <select
                v-if="item.status === 'New'"
                class="assign-select"
                :value="item.assigneeUserId || ''"
                aria-label="Назначить исполнителя"
                @change="onAssigneeChange(item, $event)"
              >
                <option value="">Назначить...</option>
                <option v-for="user in users" :key="user.id" :value="user.id">
                  {{ user.fullName }}
                </option>
              </select>

              <div v-if="isAssignedToMe(item)" class="action-buttons">
                <button
                  v-if="item.status === 'New'"
                  class="action-button"
                  type="button"
                  @click="setStatus(item, 'InProgress')"
                >
                  В работу
                </button>
                <button
                  v-if="item.status === 'InProgress'"
                  class="action-button"
                  type="button"
                  @click="setStatus(item, 'Closed')"
                >
                  Закрыть
                </button>
                <button
                  v-if="item.status === 'New' || item.status === 'InProgress'"
                  class="action-button action-button--danger"
                  type="button"
                  @click="setStatus(item, 'Cancelled')"
                >
                  Отменить
                </button>
              </div>

              <span v-if="item.assigneeUserId" class="assignee-note">
                {{ userName(item.assigneeUserId) }}
              </span>
            </template>
            <span v-else class="action-muted">—</span>
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<style scoped>
.table-wrap {
  overflow-x: auto;
}

.requests-table {
  width: 100%;
  min-width: 1040px;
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

.cell-id {
  display: block;
  margin-bottom: 3px;
  color: var(--muted);
  font-size: 11px;
  font-weight: 600;
}

.cell-justification {
  max-width: 340px;
  color: var(--muted);
  overflow-wrap: anywhere;
  white-space: pre-wrap;
}

.cell-contour {
  color: var(--muted);
  white-space: nowrap;
}

.cell-actions {
  min-width: 180px;
}

.assign-select {
  width: 100%;
  max-width: 190px;
  padding: 7px 8px;
  color: var(--text);
  font-size: 12px;
  background: #fff;
  border: 1px solid var(--border-strong);
  border-radius: 7px;
}

.action-buttons {
  display: flex;
  flex-wrap: wrap;
  gap: 6px;
  margin-top: 6px;
}

.action-button {
  padding: 6px 9px;
  color: var(--accent);
  font-size: 12px;
  font-weight: 700;
  background: #eff6ff;
  border: 1px solid #bfdbfe;
  border-radius: 7px;
}

.action-button:hover {
  background: #dbeafe;
}

.action-button--danger {
  color: #b91c1c;
  background: #fef2f2;
  border-color: #fecaca;
}

.action-button--danger:hover {
  background: #fee2e2;
}

.assignee-note {
  display: block;
  margin-top: 6px;
  color: var(--muted);
  font-size: 11px;
}

.action-muted {
  color: #94a3b8;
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

.empty {
  padding: 32px 22px;
  color: var(--muted);
  text-align: center;
}

@media (max-width: 760px) {
  .requests-table th,
  .requests-table td {
    padding: 12px 14px;
  }
}
</style>
