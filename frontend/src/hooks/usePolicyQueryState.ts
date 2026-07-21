import { useCallback, useEffect, useState } from 'react'
import { DEFAULT_QUERY, parseQuery, toUrlSearch } from '../lib/query'
import type { PolicyListQuery } from '../types'

// The list query lives in the URL so any dashboard view is shareable and
// bookmarkable. replaceState (not pushState) keeps typing in the search box
// from flooding browser history.
export function usePolicyQueryState() {
  const [query, setQuery] = useState<PolicyListQuery>(() => parseQuery(window.location.search))

  useEffect(() => {
    const onPopState = () => setQuery(parseQuery(window.location.search))
    window.addEventListener('popstate', onPopState)
    return () => window.removeEventListener('popstate', onPopState)
  }, [])

  useEffect(() => {
    const search = toUrlSearch(query)
    const url = search ? `${window.location.pathname}?${search}` : window.location.pathname
    window.history.replaceState(null, '', url)
  }, [query])

  const updateQuery = useCallback((patch: Partial<PolicyListQuery>) => {
    setQuery(prev => {
      const next = { ...prev, ...patch }
      // Any change other than paging itself moves the user back to page 1.
      if (!('page' in patch)) next.page = 1
      return next
    })
  }, [])

  const resetFilters = useCallback(() => {
    setQuery(prev => ({ ...DEFAULT_QUERY, sort: prev.sort, size: prev.size }))
  }, [])

  return { query, updateQuery, resetFilters }
}
