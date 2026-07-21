import { describe, expect, it } from 'vitest'
import { DEFAULT_QUERY, hasActiveFilters, parseQuery, toApiSearch, toUrlSearch } from './query'

describe('parseQuery', () => {
  it('returns defaults for an empty search string', () => {
    expect(parseQuery('')).toEqual(DEFAULT_QUERY)
  })

  it('reads pagination, sort and filters from the URL', () => {
    const query = parseQuery('?page=3&size=20&sort=premiumAmount,desc&status=Active&lineOfBusiness=A%26H&search=chan')
    expect(query.page).toBe(3)
    expect(query.size).toBe(20)
    expect(query.sort).toBe('premiumAmount,desc')
    expect(query.status).toBe('Active')
    expect(query.lineOfBusiness).toBe('A&H')
    expect(query.search).toBe('chan')
  })

  it('falls back to defaults for invalid page and size values', () => {
    const query = parseQuery('?page=-2&size=999')
    expect(query.page).toBe(DEFAULT_QUERY.page)
    expect(query.size).toBe(DEFAULT_QUERY.size)
  })
})

describe('toUrlSearch', () => {
  it('omits default values so shared links stay short', () => {
    expect(toUrlSearch({ ...DEFAULT_QUERY })).toBe('')
  })

  it('round-trips a query through the URL, including A&H encoding', () => {
    const query = { ...DEFAULT_QUERY, page: 2, lineOfBusiness: 'A&H', region: 'Singapore' }
    expect(parseQuery(`?${toUrlSearch(query)}`)).toEqual(query)
  })
})

describe('toApiSearch', () => {
  it('always sends explicit pagination and sort', () => {
    const params = new URLSearchParams(toApiSearch({ ...DEFAULT_QUERY }))
    expect(params.get('page')).toBe('1')
    expect(params.get('size')).toBe(String(DEFAULT_QUERY.size))
    expect(params.get('sort')).toBe(DEFAULT_QUERY.sort)
  })

  it('includes only non-empty filters', () => {
    const params = new URLSearchParams(toApiSearch({ ...DEFAULT_QUERY, status: 'Pending' }))
    expect(params.get('status')).toBe('Pending')
    expect(params.has('region')).toBe(false)
    expect(params.has('search')).toBe(false)
  })
})

describe('hasActiveFilters', () => {
  it('is false for the default query and true once a filter is set', () => {
    expect(hasActiveFilters({ ...DEFAULT_QUERY })).toBe(false)
    expect(hasActiveFilters({ ...DEFAULT_QUERY, search: 'POL' })).toBe(true)
  })
})
