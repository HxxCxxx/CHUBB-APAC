interface BulkActionsBarProps {
  count: number
  busy: boolean
  error: string
  onFlag: () => void
  onUnflag: () => void
  onClear: () => void
}

export function BulkActionsBar({ count, busy, error, onFlag, onUnflag, onClear }: BulkActionsBarProps) {
  if (count === 0) return null

  return (
    <div className="bulk-bar">
      <p className="bulk-count">
        <strong>{count}</strong> selected
      </p>
      <div className="bulk-actions">
        <button type="button" className="button" onClick={onFlag} disabled={busy}>
          Flag for review
        </button>
        <button type="button" className="button ghost" onClick={onUnflag} disabled={busy}>
          Remove flag
        </button>
        <button type="button" className="button ghost" onClick={onClear} disabled={busy}>
          Clear selection
        </button>
      </div>
      {busy && <p className="bulk-status">Updating…</p>}
      {error && (
        <p className="bulk-error" role="alert">
          {error}
        </p>
      )}
    </div>
  )
}
