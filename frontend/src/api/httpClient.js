const API_BASE = '/api'

export async function apiGet(path) {
  const response = await fetch(`${API_BASE}${path}`, {
    headers: {
      Accept: 'application/json',
    },
  })

  if (!response.ok) {
    throw new Error(`Error HTTP ${response.status} al consultar ${path}`)
  }

  return response.json()
}

export function getHealth() {
  return apiGet('/health')
}
