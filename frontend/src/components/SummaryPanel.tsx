import { formatAmount, formatNumber } from '../lib/format'
import type { PolicySummary } from '../types'
import { StatusBadge } from './StatusBadge'

interface SummaryPanelProps {
  summary: PolicySummary | null
  loading: boolean
  error: string | null
  onRetry: () => void
}

export function SummaryPanel({ summary, loading, error, onRetry }: SummaryPanelProps) {
  if (error) {
    return (
      <section className="summary" aria-label="Summary statistics">
        <div className="feedback" role="alert">
          <p className="feedback-title">Summary unavailable</p>
          <p className="feedback-detail">{error}</p>
          <button type="button" className="button" onClick={onRetry}>
            Retry
          </button>
        </div>
      </section>
    )
  }

  if (!summary) {
    return (
      <section className="summary" aria-label="Summary statistics" aria-busy={loading}>
        <div className="summary-grid" aria-hidden="true">
          {[0, 1, 2, 3].map(index => (
            <div key={index} className="card skeleton-card" />
          ))}
        </div>
      </section>
    )
  }

  return (
    <section className="summary" aria-label="Summary statistics" aria-busy={loading}>
      <div className={loading ? 'summary-grid is-loading' : 'summary-grid'}>
        <div className="card stat-card">
          <p className="stat-label">Total policies</p>
          <p className="stat-value">{formatNumber(summary.totalPolicies)}</p>
          <p className="stat-caption">matching current filters</p>
        </div>
        <div className="card stat-card">
          <p className="stat-label">Expiring soon</p>
          <p className="stat-value">{formatNumber(summary.expiringSoonCount)}</p>
          <p className="stat-caption">active, within {summary.expiringSoonWindowDays} days</p>
        </div>
        <div className="card list-card">
          <p className="stat-label">Policies by status</p>
          <ul>
            {Object.entries(summary.countsByStatus).map(([status, count]) => (
              <li key={status}>
                <StatusBadge status={status} />
                <span className="list-value">{formatNumber(count)}</span>
              </li>
            ))}
          </ul>
        </div>
        <div className="card list-card">
          <p className="stat-label">Premium by line of business</p>
          <ul>
            {Object.entries(summary.totalPremiumByLineOfBusiness).map(([lineOfBusiness, total]) => (
              <li key={lineOfBusiness}>
                <span>{lineOfBusiness}</span>
                <span className="list-value">{formatAmount(total)}</span>
              </li>
            ))}
          </ul>
          <p className="stat-caption">Totals aggregate across policy currencies.</p>
        </div>
      </div>
    </section>
  )
}
