export function ErrorState({ message, onRetry }: { message: string; onRetry: () => void }) {
  return (
    <div className="feedback" role="alert">
      <p className="feedback-title">Something went wrong</p>
      <p className="feedback-detail">{message}</p>
      <button type="button" className="button" onClick={onRetry}>
        Retry
      </button>
    </div>
  )
}

export function EmptyState({
  filtered,
  onClearFilters,
}: {
  filtered: boolean
  onClearFilters: () => void
}) {
  return (
    <div className="feedback">
      <p className="feedback-title">No policies found</p>
      {filtered ? (
        <>
          <p className="feedback-detail">No policies match the current filters.</p>
          <button type="button" className="button" onClick={onClearFilters}>
            Clear filters
          </button>
        </>
      ) : (
        <p className="feedback-detail">There are no policies in the system yet.</p>
      )}
    </div>
  )
}
