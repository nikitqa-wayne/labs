import { ref } from 'vue'

export const items = ref([])

export function setItems(nextItems) {
  items.value = nextItems
}

export function addItem(item) {
  items.value.push(item)
}

export function replaceItem(updated) {
  const index = items.value.findIndex((item) => item.id === updated.id)
  if (index !== -1) {
    items.value[index] = updated
  }
}
