<script setup>
defineProps({
  items: {
    type: Array,
    required: true,
  },
})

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
        </tr>
      </thead>
      <tbody>
        <tr v-if="items.length === 0">
          <td colspan="5" class="empty">Заявок пока нет</td>
        </tr>
        <tr v-for="item in items" :key="item.id">
          <td class="cell-number">{{ item.requestNumber }}</td>
          <td>{{ item.purpose }}</td>
          <td class="cell-justification">{{ item.justification }}</td>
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
</template>

<style scoped>
.table-wrap {
  overflow-x: auto;
}

.requests-table {
  width: 100%;
  min-width: 900px;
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
