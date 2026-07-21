const STATUS_CLASS: Record<string, string> = {
  Active: 'badge-active',
  Expired: 'badge-expired',
  Pending: 'badge-pending',
  Cancelled: 'badge-cancelled',
}

export function StatusBadge({ status }: { status: string }) {
  return <span className={`badge ${STATUS_CLASS[status] ?? ''}`}>{status}</span>
}
