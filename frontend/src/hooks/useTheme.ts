import { useCallback, useEffect, useState } from 'react'
import { storage } from '../lib/storage'

export type ThemePreference = 'light' | 'dark' | 'system'

const THEME_KEY = 'theme'

// 'system' follows prefers-color-scheme live; explicit choices persist via the
// storage abstraction and are picked up before paint by the index.html boot script.
export function useTheme() {
  const [preference, setPreference] = useState<ThemePreference>(() => {
    const stored = storage.get<string>(THEME_KEY)
    return stored === 'light' || stored === 'dark' ? stored : 'system'
  })

  useEffect(() => {
    const media = window.matchMedia('(prefers-color-scheme: dark)')
    const apply = () => {
      const resolved = preference === 'system' ? (media.matches ? 'dark' : 'light') : preference
      document.documentElement.setAttribute('data-theme', resolved)
    }
    apply()
    if (preference !== 'system') return
    media.addEventListener('change', apply)
    return () => media.removeEventListener('change', apply)
  }, [preference])

  const setThemePreference = useCallback((next: ThemePreference) => {
    setPreference(next)
    if (next === 'system') storage.remove(THEME_KEY)
    else storage.set(THEME_KEY, next)
  }, [])

  return { preference, setThemePreference }
}
