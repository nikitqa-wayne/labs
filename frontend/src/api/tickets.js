import { getToken } from './auth.js'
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
    xss: params.get('xss') === '1',
  }
}

function authHeaders() {
  const token = getToken()
  return token ? { Authorization: `Bearer ${token}` } : {}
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

  const response = await fetch(`${baseUrl}/api/access-requests`, {
    headers: authHeaders(),
  })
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
      ...authHeaders(),
    },
    body: JSON.stringify(body),
  })

  return readResponse(response)
}

export async function getUsers() {
  const response = await fetch(`${baseUrl}/api/users?role=SecurityAdmin`, {
    headers: authHeaders(),
  })

  return readResponse(response)
}

export async function assignTicket(id, assigneeUserId) {
  const response = await fetch(`${baseUrl}/api/access-requests/${id}/assignee`, {
    method: 'PATCH',
    headers: {
      'Content-Type': 'application/json',
      ...authHeaders(),
    },
    body: JSON.stringify({ assigneeUserId }),
  })

  return readResponse(response)
}

export async function changeTicketStatus(id, status) {
  const response = await fetch(`${baseUrl}/api/access-requests/${id}/status`, {
    method: 'PATCH',
    headers: {
      'Content-Type': 'application/json',
      ...authHeaders(),
    },
    body: JSON.stringify({ status }),
  })

  return readResponse(response)
}

export function getApiErrorMessage(error) {
  if (error?.status === 400) {
    return 'Проверьте поля: сервер отклонил данные.'
  }

  if (error?.status === 401) {
    return 'Нужно войти в систему.'
  }

  if (error?.status === 403) {
    return 'Недостаточно прав для этого действия.'
  }

  if (error?.status === 409) {
    return error.data?.detail || 'Действие противоречит состоянию заявки.'
  }

  if (error?.status === 500) {
    return 'Сервер не смог обработать запрос. Попробуйте позже.'
  }

  return 'Нет связи с сервером. Проверьте, что приложение запущено.'
}
