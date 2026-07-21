import { useCallback } from 'react'
import { getPolicies, getPolicySummary } from '../api/policies'
import { toApiSearch, toSummarySearch } from '../lib/query'
import type { PolicyListQuery } from '../types'
import { useAsyncData } from './useAsyncData'

export function usePolicies(query: PolicyListQuery) {
  const search = toApiSearch(query)
  const fetcher = useCallback((signal: AbortSignal) => getPolicies(search, signal), [search])
  return useAsyncData(fetcher)
}

export function usePolicySummary(query: PolicyListQuery) {
  const search = toSummarySearch(query)
  const fetcher = useCallback((signal: AbortSignal) => getPolicySummary(search, signal), [search])
  return useAsyncData(fetcher)
}
