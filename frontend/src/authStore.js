import { ref } from 'vue'
import {
  clearStoredSession,
  getStoredSession,
  persistSession,
} from './api/auth.js'

export const session = ref(getStoredSession())

export function setSession(data) {
  persistSession(data)
  session.value = getStoredSession()
}

export function logout() {
  clearStoredSession()
  session.value = null
}
