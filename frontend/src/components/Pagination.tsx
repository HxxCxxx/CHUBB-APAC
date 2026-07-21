import { PAGE_SIZES } from '../lib/constants'
import { formatNumber } from '../lib/format'

interface PaginationProps {
  page: number
  totalPages: number
  totalItems: number
  size: number
  onPageChange: (page: number) => void
  onSizeChange: (size: number) => void
}

export function Pagination({
  page,
  totalPages,
  totalItems,
  size,
  onPageChange,
  onSizeChange,
}: PaginationProps) {
  const lastPage = Math.max(1, totalPages)

  return (
    <nav className="pagination" aria-label="Pagination">
      <p className="pagination-status" aria-live="polite">
        {formatNumber(totalItems)} {totalItems === 1 ? 'policy' : 'policies'} · page {page} of{' '}
        {lastPage}
      </p>
      <div className="pagination-controls">
        <label className="page-size">
          <span>Rows per page</span>
          <select value={size} onChange={event => onSizeChange(Number(event.target.value))}>
            {PAGE_SIZES.map(option => (
              <option key={option} value={option}>
                {option}
              </option>
            ))}
          </select>
        </label>
        <button
          type="button"
          className="button ghost"
          onClick={() => onPageChange(page - 1)}
          disabled={page <= 1}
        >
          Previous
        </button>
        <button
          type="button"
          className="button ghost"
          onClick={() => onPageChange(page + 1)}
          disabled={page >= lastPage}
        >
          Next
        </button>
      </div>
    </nav>
  )
}
