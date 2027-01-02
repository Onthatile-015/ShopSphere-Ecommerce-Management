const API_URL = import.meta.env.VITE_API_URL

export async function api(path, { method = 'GET', body, token } = {}) {
  const headers = {}
  if (body) headers['Content-Type'] = 'application/json'
  if (token) headers.Authorization = `Bearer ${token}`

  const res = await fetch(`${API_URL}${path}`, {
    method,
    headers,
    body: body ? JSON.stringify(body) : undefined,
  })

  if (res.status === 204) return null
  const data = await res.json().catch(() => null)

  if (!res.ok) {
    const firstValidationError = data?.errors
      ? Object.values(data.errors).flat()[0]
      : null
    throw new Error(
      firstValidationError || data?.detail || data?.message || 'Something went wrong'
    )
  }
  return data
}