import { beforeEach, describe, expect, it } from 'vitest'
import { storage } from './storage'

describe('storage', () => {
  beforeEach(() => {
    window.localStorage.clear()
  })

  it('round-trips JSON values', () => {
    storage.set('prefs', { theme: 'dark', size: 20 })
    expect(storage.get('prefs')).toEqual({ theme: 'dark', size: 20 })
  })

  it('returns null for missing keys', () => {
    expect(storage.get('missing')).toBeNull()
  })

  it('returns null instead of throwing on corrupt data', () => {
    window.localStorage.setItem('chubb-apac:bad', '{not json')
    expect(storage.get('bad')).toBeNull()
  })

  it('removes values', () => {
    storage.set('theme', 'dark')
    storage.remove('theme')
    expect(storage.get('theme')).toBeNull()
  })
})
