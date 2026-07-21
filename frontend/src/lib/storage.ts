// Thin abstraction over localStorage: namespaced keys, JSON values, and
// graceful degradation when storage is unavailable (private mode, quota, SSR).
const PREFIX = 'chubb-apac:'

export const storage = {
  get<T>(key: string): T | null {
    try {
      const raw = window.localStorage.getItem(PREFIX + key)
      return raw === null ? null : (JSON.parse(raw) as T)
    } catch {
      return null
    }
  },

  set(key: string, value: unknown): void {
    try {
      window.localStorage.setItem(PREFIX + key, JSON.stringify(value))
    } catch {
      // Storage unavailable — preferences simply won't persist.
    }
  },

  remove(key: string): void {
    try {
      window.localStorage.removeItem(PREFIX + key)
    } catch {
      // Storage unavailable — nothing to remove.
    }
  },
}
