import { useTheme, type ThemePreference } from '../hooks/useTheme'

export function ThemeToggle() {
  const { preference, setThemePreference } = useTheme()

  return (
    <label className="theme-toggle">
      <span>Theme</span>
      <select
        value={preference}
        onChange={event => setThemePreference(event.target.value as ThemePreference)}
      >
        <option value="system">System</option>
        <option value="light">Light</option>
        <option value="dark">Dark</option>
      </select>
    </label>
  )
}
