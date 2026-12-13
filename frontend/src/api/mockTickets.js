const delay = (ms) => new Promise((resolve) => setTimeout(resolve, ms))

let nextId = 5

const seed = [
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
]

export async function mockGetTickets({ force500 = false, empty = false, xss = false } = {}) {
  await delay(500)

  if (force500) {
    return {
      ok: false,
      status: 500,
      data: { message: 'Сервер не смог обработать запрос.' },
    }
  }

  if (empty) {
    return { ok: true, status: 200, data: [] }
  }

  const items = seed.map((item) => ({ ...item }))

  if (xss) {
    items.push({
      id: 99,
      requestNumber: 'VPN-2026-099',
      purpose: 'Проверка безопасного вывода описания',
      justification:
        '<script>alert(1)</script> Это обоснование должно отображаться как текст, а не выполняться.',
      contourId: 1,
      status: 'New',
    })
  }

  return { ok: true, status: 200, data: items }
}

export async function mockCreateTicket(body, { force500 = false } = {}) {
  await delay(500)

  if (force500) {
    return {
      ok: false,
      status: 500,
      data: { message: 'Сервер не смог обработать запрос.' },
    }
  }

  const purpose = String(body.purpose ?? '').trim()
  const justification = String(body.justification ?? '').trim()
  const contourId = Number(body.contourId)

  if (purpose.length < 5 || purpose.length > 80) {
    return {
      ok: false,
      status: 400,
      data: { message: 'Цель: от 5 до 80 символов.' },
    }
  }

  if (!Number.isInteger(contourId) || contourId <= 0) {
    return {
      ok: false,
      status: 400,
      data: { message: 'Контур: целое число больше нуля.' },
    }
  }

  if (justification.length < 10 || justification.length > 500) {
    return {
      ok: false,
      status: 400,
      data: { message: 'Обоснование: от 10 до 500 символов.' },
    }
  }

  const item = {
    id: nextId,
    requestNumber: `VPN-2026-${String(nextId).padStart(3, '0')}`,
    purpose,
    contourId,
    justification,
    status: 'New',
  }

  nextId += 1
  seed.push(item)

  return { ok: true, status: 201, data: item }
}
