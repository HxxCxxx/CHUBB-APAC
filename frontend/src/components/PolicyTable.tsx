import { useEffect, useRef } from 'react'
import { formatCurrency, formatDate } from '../lib/format'
import type { Policy } from '../types'
import { StatusBadge } from './StatusBadge'

const SORTABLE_COLUMNS: { key: string; label: string; numeric?: boolean }[] = [
  { key: 'policyNumber', label: 'Policy #' },
  { key: 'policyholderName', label: 'Policyholder' },
  { key: 'lineOfBusiness', label: 'Line of business' },
  { key: 'status', label: 'Status' },
  { key: 'premiumAmount', label: 'Premium', numeric: true },
  { key: 'region', label: 'Region' },
  { key: 'effectiveDate', label: 'Effective' },
  { key: 'expiryDate', label: 'Expiry' },
]

const SKELETON_ROWS = 8

interface PolicyTableProps {
  policies: Policy[]
  loading: boolean
  sort: string
  onSortChange: (sort: string) => void
  selectedIds: ReadonlySet<string>
  onToggleRow: (id: string) => void
  onToggleAll: (ids: string[], selected: boolean) => void
}

export function PolicyTable({
  policies,
  loading,
  sort,
  onSortChange,
  selectedIds,
  onToggleRow,
  onToggleAll,
}: PolicyTableProps) {
  const [sortField, sortDirection = 'asc'] = sort.split(',')
  const pageIds = policies.map(policy => policy.id)
  const selectedOnPage = pageIds.filter(id => selectedIds.has(id)).length
  const allSelected = policies.length > 0 && selectedOnPage === policies.length

  const headerCheckboxRef = useRef<HTMLInputElement>(null)
  useEffect(() => {
    if (headerCheckboxRef.current) {
      headerCheckboxRef.current.indeterminate = selectedOnPage > 0 && !allSelected
    }
  }, [selectedOnPage, allSelected])

  const handleSort = (key: string) => {
    const nextDirection = sortField === key && sortDirection === 'asc' ? 'desc' : 'asc'
    onSortChange(`${key},${nextDirection}`)
  }

  return (
    <div className="table-scroll" aria-busy={loading}>
      <table className={loading ? 'table is-loading' : 'table'}>
        <caption className="visually-hidden">
          Insurance policies. Column headers sort the table; checkboxes select policies for bulk
          flagging.
        </caption>
        <thead>
          <tr>
            <th scope="col" className="col-select">
              <input
                ref={headerCheckboxRef}
                type="checkbox"
                checked={allSelected}
                onChange={event => onToggleAll(pageIds, event.target.checked)}
                aria-label="Select all policies on this page"
                disabled={policies.length === 0}
              />
            </th>
            {SORTABLE_COLUMNS.map(column => {
              const active = sortField === column.key
              return (
                <th
                  key={column.key}
                  scope="col"
                  className={column.numeric ? 'numeric' : undefined}
                  aria-sort={
                    active ? (sortDirection === 'desc' ? 'descending' : 'ascending') : undefined
                  }
                >
                  <button type="button" className="sort-button" onClick={() => handleSort(column.key)}>
                    {column.label}
                    <span className="sort-indicator" aria-hidden="true">
                      {active ? (sortDirection === 'desc' ? '▼' : '▲') : ''}
                    </span>
                  </button>
                </th>
              )
            })}
            <th scope="col">Underwriter</th>
            <th scope="col">Flag</th>
          </tr>
        </thead>
        <tbody>
          {policies.length === 0 && loading
            ? Array.from({ length: SKELETON_ROWS }, (_, row) => (
                <tr key={row} aria-hidden="true">
                  <td className="col-select">
                    <span className="skeleton skeleton-box" />
                  </td>
                  {Array.from({ length: SORTABLE_COLUMNS.length + 2 }, (_, cell) => (
                    <td key={cell}>
                      <span className="skeleton" />
                    </td>
                  ))}
                </tr>
              ))
            : policies.map(policy => (
                <tr key={policy.id} className={selectedIds.has(policy.id) ? 'is-selected' : undefined}>
                  <td className="col-select">
                    <input
                      type="checkbox"
                      checked={selectedIds.has(policy.id)}
                      onChange={() => onToggleRow(policy.id)}
                      aria-label={`Select policy ${policy.policyNumber}`}
                    />
                  </td>
                  <td>{policy.policyNumber}</td>
                  <td>{policy.policyholderName}</td>
                  <td>{policy.lineOfBusiness}</td>
                  <td>
                    <StatusBadge status={policy.status} />
                  </td>
                  <td className="numeric">{formatCurrency(policy.premiumAmount, policy.currency)}</td>
                  <td>{policy.region}</td>
                  <td>{formatDate(policy.effectiveDate)}</td>
                  <td>{formatDate(policy.expiryDate)}</td>
                  <td>{policy.underwriter ?? '—'}</td>
                  <td>
                    {policy.flaggedForReview ? (
                      <span className="badge badge-flagged">Flagged</span>
                    ) : (
                      <span aria-hidden="true">—</span>
                    )}
                  </td>
                </tr>
              ))}
        </tbody>
      </table>
    </div>
  )
}
