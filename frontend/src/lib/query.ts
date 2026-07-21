import { PAGE_SIZES } from './constants'
import type { PolicyFilterKey, PolicyListQuery } from '../types'

export const DEFAULT_QUERY: PolicyListQuery = {
  page: 1,
  size: 10,
  sort: 'policyNumber,asc',
  status: '',
  lineOfBusiness: '',
  region: '',
  effectiveDateFrom: '',
  effectiveDateTo: '',
  search: '',
}

const FILTER_KEYS: PolicyFilterKey[] = [
  'status',
  'lineOfBusiness',
  'region',
  'effectiveDateFrom',
  'effectiveDateTo',
  'search',
]

export function parseQuery(search: string): PolicyListQuery {
  const params = new URLSearchParams(search)
  const query = { ...DEFAULT_QUERY }

  const page = Number(params.get('page'))
  if (Number.isInteger(page) && page > 0) query.page = page

  const size = Number(params.get('size'))
  if ((PAGE_SIZES as readonly number[]).includes(size)) query.size = size

  const sort = params.get('sort')
  if (sort) query.sort = sort

  for (const key of FILTER_KEYS) {
    const value = params.get(key)
    if (value) query[key] = value
  }

  return query
}

/** Browser URL: omit defaults so shared links stay short. */
export function toUrlSearch(query: PolicyListQuery): string {
  const params = new URLSearchParams()
  if (query.page !== DEFAULT_QUERY.page) params.set('page', String(query.page))
  if (query.size !== DEFAULT_QUERY.size) params.set('size', String(query.size))
  if (query.sort !== DEFAULT_QUERY.sort) params.set('sort', query.sort)
  for (const key of FILTER_KEYS) {
    if (query[key]) params.set(key, query[key])
  }
  return params.toString()
}

/** API list request: pagination and sort are always explicit. */
export function toApiSearch(query: PolicyListQuery): string {
  const params = new URLSearchParams()
  params.set('page', String(query.page))
  params.set('size', String(query.size))
  params.set('sort', query.sort)
  for (const key of FILTER_KEYS) {
    if (query[key]) params.set(key, query[key])
  }
  return params.toString()
}

/** API summary request: filters only — summary ignores pagination and sort. */
export function toSummarySearch(query: PolicyListQuery): string {
  const params = new URLSearchParams()
  for (const key of FILTER_KEYS) {
    if (query[key]) params.set(key, query[key])
  }
  return params.toString()
}

export function hasActiveFilters(query: PolicyListQuery): boolean {
  return FILTER_KEYS.some(key => query[key] !== '')
}
