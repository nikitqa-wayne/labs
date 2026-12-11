import { ref } from 'vue'

export const items = ref([
  {
    id: 1,
    requestNumber: 'VPN-2026-001',
    purpose: 'Доступ к корпоративному контуру для работы из дома',
    justification: 'Согласование схемы подключения объекта, доступ на две недели.',
    contourId: 2,
    status: 'New',
  },
  {
    id: 2,
    requestNumber: 'VPN-2026-002',
    purpose: 'Настройка доступа к технологическому контуру',
    justification: 'Проверка оборудования АСУ ТП перед пуском.',
    contourId: 4,
    status: 'InProgress',
  },
  {
    id: 3,
    requestNumber: 'VPN-2026-003',
    purpose: 'Проверка публичного сервиса в DMZ',
    justification: 'Тестирование нового внешнего сервиса перед публикацией.',
    contourId: 3,
    status: 'Closed',
  },
  {
    id: 4,
    requestNumber: 'VPN-2026-004',
    purpose: 'Доступ к корпоративному контуру для аудита',
    justification: 'Проверка прав доступа в рамках внутреннего аудита.',
    contourId: 2,
    status: 'Cancelled',
  },
])

let nextId = 5

export function addItem({ purpose, contourId, justification }) {
  const item = {
    id: nextId,
    requestNumber: `VPN-2026-${String(nextId).padStart(3, '0')}`,
    purpose,
    contourId,
    justification,
    status: 'New',
  }

  nextId += 1
  items.value.push(item)

  return item
}
