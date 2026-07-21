export class ApiError extends Error {
  readonly status?: number

  constructor(message: string, status?: number) {
    super(message)
    this.name = 'ApiError'
    this.status = status
  }
}

// Resolution order, most to least specific:
//   1. window.__RUNTIME_CONFIG__.API_BASE_URL - runtime, set in public/config.js,
//      editable on the deployed server without rebuilding.
//   2. VITE_API_BASE_URL - build-time env (.env.production / .env.development),
//      baked into the bundle when `npm run build` runs.
//   3. '' (relative paths) - works whenever frontend and backend share an origin,
//      or via the Vite dev proxy locally.
// Leaving both unset/empty is the correct default for a same-origin deployment;
// only set one of them if the API genuinely lives on a different domain.
const API_BASE_URL = window.__RUNTIME_CONFIG__?.API_BASE_URL || import.meta.env.VITE_API_BASE_URL || ''

export async function request<T>(path: string, init?: RequestInit): Promise<T> {
  let response: Response
  try {
    response = await fetch(`${API_BASE_URL}${path}`, {
      ...init,
      headers: {
        Accept: 'application/json',
        ...(init?.body ? { 'Content-Type': 'application/json' } : {}),
        ...init?.headers,
      },
    })
  } catch (error) {
    if (error instanceof DOMException && error.name === 'AbortError') throw error
    throw new ApiError('Cannot reach the server. Check that the backend is running.')
  }

  if (!response.ok) {
    let detail = ''
    try {
      const body = (await response.json()) as { error?: string; title?: string }
      detail = body.error ?? body.title ?? ''
    } catch {
      // Non-JSON error body — fall back to the status code message.
    }
    throw new ApiError(detail || `Request failed with status ${response.status}.`, response.status)
  }

  return (await response.json()) as T
}
