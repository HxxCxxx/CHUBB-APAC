import { useEffect, useState } from 'react'
import { useDebouncedValue } from '../hooks/useDebouncedValue'
import { LINES_OF_BUSINESS, REGIONS, STATUSES } from '../lib/constants'
import { hasActiveFilters } from '../lib/query'
import type { PolicyListQuery } from '../types'

interface FiltersBarProps {
  query: PolicyListQuery
  onChange: (patch: Partial<PolicyListQuery>) => void
  onReset: () => void
}

export function FiltersBar({ query, onChange, onReset }: FiltersBarProps) {
  const [searchDraft, setSearchDraft] = useState(query.search)
  const debouncedSearch = useDebouncedValue(searchDraft, 350)

  // Keep the draft in sync when filters are cleared externally.
  useEffect(() => {
    setSearchDraft(query.search)
  }, [query.search])

  useEffect(() => {
    if (debouncedSearch !== query.search) onChange({ search: debouncedSearch })
  }, [debouncedSearch, query.search, onChange])

  return (
    <form className="filters" role="search" aria-label="Filter policies" onSubmit={event => event.preventDefault()}>
      <div className="field field-grow">
        <label htmlFor="filter-search">Search</label>
        <input
          id="filter-search"
          type="search"
          placeholder="Policy number, policyholder or underwriter"
          value={searchDraft}
          onChange={event => setSearchDraft(event.target.value)}
        />
      </div>
      <div className="field">
        <label htmlFor="filter-status">Status</label>
        <select
          id="filter-status"
          value={query.status}
          onChange={event => onChange({ status: event.target.value })}
        >
          <option value="">All</option>
          {STATUSES.map(status => (
            <option key={status} value={status}>
              {status}
            </option>
          ))}
        </select>
      </div>
      <div className="field">
        <label htmlFor="filter-lob">Line of business</label>
        <select
          id="filter-lob"
          value={query.lineOfBusiness}
          onChange={event => onChange({ lineOfBusiness: event.target.value })}
        >
          <option value="">All</option>
          {LINES_OF_BUSINESS.map(lineOfBusiness => (
            <option key={lineOfBusiness} value={lineOfBusiness}>
              {lineOfBusiness}
            </option>
          ))}
        </select>
      </div>
      <div className="field">
        <label htmlFor="filter-region">Region</label>
        <select
          id="filter-region"
          value={query.region}
          onChange={event => onChange({ region: event.target.value })}
        >
          <option value="">All</option>
          {REGIONS.map(region => (
            <option key={region} value={region}>
              {region}
            </option>
          ))}
        </select>
      </div>
      <div className="field">
        <label htmlFor="filter-date-from">Effective from</label>
        <input
          id="filter-date-from"
          type="date"
          value={query.effectiveDateFrom}
          onChange={event => onChange({ effectiveDateFrom: event.target.value })}
        />
      </div>
      <div className="field">
        <label htmlFor="filter-date-to">Effective to</label>
        <input
          id="filter-date-to"
          type="date"
          value={query.effectiveDateTo}
          onChange={event => onChange({ effectiveDateTo: event.target.value })}
        />
      </div>
      <button
        type="button"
        className="button ghost"
        onClick={onReset}
        disabled={!hasActiveFilters(query)}
      >
        Clear filters
      </button>
    </form>
  )
}
