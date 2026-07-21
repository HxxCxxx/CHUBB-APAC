export function formatNumber(value: number): string {
  return new Intl.NumberFormat('en').format(value)
}

export function formatAmount(value: number): string {
  return new Intl.NumberFormat('en', { maximumFractionDigits: 0 }).format(value)
}

export function formatCurrency(amount: number, currency: string): string {
  try {
    return new Intl.NumberFormat('en', {
      style: 'currency',
      currency,
      maximumFractionDigits: 0,
    }).format(amount)
  } catch {
    return `${currency} ${formatAmount(amount)}`
  }
}

export function formatDate(isoDate: string): string {
  const date = new Date(isoDate)
  return Number.isNaN(date.getTime())
    ? isoDate
    : new Intl.DateTimeFormat('en', { dateStyle: 'medium' }).format(date)
}
