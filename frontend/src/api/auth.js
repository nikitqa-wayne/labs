const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'
const TOKEN_KEY = 'vpn_access_token'
const USER_KEY = 'vpn_access_user'
const EXPIRES_KEY = 'vpn_access_expires_at'

async function readJson(response) {
  try {
    return await response.json()
  } catch {
    return null
  }
}

export function getStoredSession() {
  try {
    const token = localStorage.getItem(TOKEN_KEY)
    const rawUser = localStorage.getItem(USER_KEY)
    const expiresAt = localStorage.getItem(EXPIRES_KEY)

    if (!token || !rawUser) {
      return null
    }

    return {
      token,
      user: JSON.parse(rawUser),
      expiresAt,
    }
  } catch {
    return null
  }
}

export function persistSession(data) {
  localStorage.setItem(TOKEN_KEY, data.token)
  localStorage.setItem(USER_KEY, JSON.stringify(data.user))
  localStorage.setItem(EXPIRES_KEY, data.expiresAt || '')
}

export function clearStoredSession() {
  localStorage.removeItem(TOKEN_KEY)
  localStorage.removeItem(USER_KEY)
  localStorage.removeItem(EXPIRES_KEY)
}

export function getToken() {
  return getStoredSession()?.token || ''
}

export async function login(loginValue, password) {
  const response = await fetch(`${baseUrl}/api/auth/login`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
    },
    body: JSON.stringify({ login: loginValue, password }),
  })

  const data = await readJson(response)

  if (!response.ok) {
    const error = new Error(data?.detail || `HTTP ${response.status}`)
    error.status = response.status
    error.data = data
    throw error
  }

  return data
}

export async function fetchMe() {
  const token = getToken()
  const response = await fetch(`${baseUrl}/api/auth/me`, {
    headers: token ? { Authorization: `Bearer ${token}` } : {},
  })

  const data = await readJson(response)

  if (!response.ok) {
    const error = new Error(data?.detail || `HTTP ${response.status}`)
    error.status = response.status
    error.data = data
    throw error
  }

  return data
}

export function getAuthErrorMessage(error) {
  if (error?.status === 401) {
    return 'Неверный логин или пароль.'
  }

  if (error?.status === 400) {
    return 'Проверьте логин и пароль.'
  }

  return 'Нет связи с сервером. Проверьте, что API запущен.'
}
