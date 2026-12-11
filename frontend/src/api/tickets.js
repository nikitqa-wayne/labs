import { mockCreateTicket, mockGetTickets } from './mockTickets.js'

const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'
const urlParams = new URLSearchParams(window.location.search)
const USE_MOCK =
  import.meta.env.VITE_USE_MOCK !== 'false' && !urlParams.has('real')

function getMockOptions() {
  const params = new URLSearchParams(window.location.search)

  return {
    force500: params.get('force500') === '1',
    empty: params.get('empty') === '1',
  }
}

function toApiError(result) {
  const error = new Error(result.data?.message || `HTTP ${result.status}`)
  error.status = result.status
  error.data = result.data
  return error
}

function unwrapMock(result) {
  if (!result.ok) {
    throw toApiError(result)
  }

  return result.data
}

async function readResponse(response) {
  let data = null

  try {
    data = await response.json()
  } catch {
    data = null
  }

  if (!response.ok) {
    const error = new Error(data?.message || `HTTP ${response.status}`)
    error.status = response.status
    error.data = data
    throw error
  }

  return data
}

export async function getTickets() {
  if (USE_MOCK) {
    return unwrapMock(await mockGetTickets(getMockOptions()))
  }

  const response = await fetch(`${baseUrl}/api/access-requests`)
  return readResponse(response)
}

export async function createTicket(body) {
  if (USE_MOCK) {
    return unwrapMock(await mockCreateTicket(body, getMockOptions()))
  }

  const response = await fetch(`${baseUrl}/api/access-requests`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
    },
    body: JSON.stringify(body),
  })

  return readResponse(response)
}

export function getApiErrorMessage(error) {
  if (error?.status === 400) {
    return 'Проверьте поля: сервер отклонил данные.'
  }

  if (error?.status === 500) {
    return 'Сервер не смог обработать запрос. Попробуйте позже.'
  }

  return 'Нет связи с сервером. Проверьте, что приложение запущено.'
}
