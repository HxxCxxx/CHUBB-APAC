import { useCallback, useState } from 'react'
import { flagPolicies } from './api/policies'
import { BulkActionsBar } from './components/BulkActionsBar'
import { EmptyState, ErrorState } from './components/Feedback'
import { FiltersBar } from './components/FiltersBar'
import { Pagination } from './components/Pagination'
import { PolicyTable } from './components/PolicyTable'
import { SummaryPanel } from './components/SummaryPanel'
import { ThemeToggle } from './components/ThemeToggle'
import { usePolicies, usePolicySummary } from './hooks/usePolicyData'
import { usePolicyQueryState } from './hooks/usePolicyQueryState'
import { hasActiveFilters } from './lib/query'

export default function App() {
  const { query, updateQuery, resetFilters } = usePolicyQueryState()
  const policies = usePolicies(query)
  const summary = usePolicySummary(query)

  const [selectedIds, setSelectedIds] = useState<ReadonlySet<string>>(new Set())
  const [flagBusy, setFlagBusy] = useState(false)
  const [flagError, setFlagError] = useState('')
  const [flagMessage, setFlagMessage] = useState('')

  const pageItems = policies.data?.items ?? []

  const toggleRow = useCallback((id: string) => {
    setSelectedIds(prev => {
      const next = new Set(prev)
      if (next.has(id)) next.delete(id)
      else next.add(id)
      return next
    })
  }, [])

  const toggleAll = useCallback((ids: string[], selected: boolean) => {
    setSelectedIds(prev => {
      const next = new Set(prev)
      for (const id of ids) {
        if (selected) next.add(id)
        else next.delete(id)
      }
      return next
    })
  }, [])

  const clearSelection = useCallback(() => setSelectedIds(new Set()), [])

  const applyFlag = async (flag: boolean) => {
    const ids = [...selectedIds]
    setFlagBusy(true)
    setFlagError('')
    setFlagMessage('')
    try {
      await flagPolicies(ids, flag)
      setSelectedIds(new Set())
      setFlagMessage(
        `${ids.length} ${ids.length === 1 ? 'policy' : 'policies'} ${
          flag ? 'flagged for review' : 'unflagged'
        }.`,
      )
      policies.reload()
    } catch (error) {
      setFlagError(error instanceof Error ? error.message : 'Flagging failed.')
    } finally {
      setFlagBusy(false)
    }
  }

  return (
    <div className="app-shell">
      <header className="app-header">
        <div>
          <h1>Policy Management</h1>
          <p className="app-subtitle">Chubb APAC · operations dashboard</p>
        </div>
        <ThemeToggle />
      </header>

      <main className="app-main">
        <SummaryPanel
          summary={summary.data}
          loading={summary.loading}
          error={summary.error}
          onRetry={summary.reload}
        />

        <section className="panel" aria-label="Policies">
          <FiltersBar query={query} onChange={updateQuery} onReset={resetFilters} />

          <BulkActionsBar
            count={selectedIds.size}
            busy={flagBusy}
            error={flagError}
            onFlag={() => void applyFlag(true)}
            onUnflag={() => void applyFlag(false)}
            onClear={clearSelection}
          />

          <p className="status-line" role="status" aria-live="polite">
            {flagMessage}
          </p>

          {policies.error ? (
            <ErrorState message={policies.error} onRetry={policies.reload} />
          ) : !policies.loading && pageItems.length === 0 ? (
            <EmptyState filtered={hasActiveFilters(query)} onClearFilters={resetFilters} />
          ) : (
            <>
              <PolicyTable
                policies={pageItems}
                loading={policies.loading}
                sort={query.sort}
                onSortChange={sort => updateQuery({ sort })}
                selectedIds={selectedIds}
                onToggleRow={toggleRow}
                onToggleAll={toggleAll}
              />
              <Pagination
                page={policies.data?.page ?? query.page}
                totalPages={policies.data?.totalPages ?? 1}
                totalItems={policies.data?.totalItems ?? 0}
                size={query.size}
                onPageChange={page => updateQuery({ page })}
                onSizeChange={size => updateQuery({ size })}
              />
            </>
          )}
        </section>
      </main>
    </div>
  )
}
