import { describe, expect, it, vi } from 'vitest'
import { fireEvent, render, screen } from '@testing-library/react'
import '@testing-library/jest-dom/vitest'
import { SummaryPanel } from './SummaryPanel'
import type { PolicySummary } from '../types'

const summary: PolicySummary = {
  totalPolicies: 204,
  countsByStatus: { Active: 80, Expired: 52, Pending: 40, Cancelled: 32 },
  totalPremiumByLineOfBusiness: {
    Property: 41250000,
    Casualty: 3800000,
    'A&H': 9120000,
    Marine: 12000000,
  },
  expiringSoonCount: 12,
  expiringSoonWindowDays: 30,
}

describe('SummaryPanel', () => {
  it('renders the aggregated statistics', () => {
    render(<SummaryPanel summary={summary} loading={false} error={null} onRetry={() => {}} />)

    expect(screen.getByText('204')).toBeInTheDocument()
    expect(screen.getByText('12')).toBeInTheDocument()
    expect(screen.getByText('active, within 30 days')).toBeInTheDocument()
    expect(screen.getByText('A&H')).toBeInTheDocument()
    expect(screen.getByText('41,250,000')).toBeInTheDocument()
  })

  it('shows an error state with a working retry action', () => {
    const onRetry = vi.fn()
    render(<SummaryPanel summary={null} loading={false} error="Server unreachable" onRetry={onRetry} />)

    expect(screen.getByRole('alert')).toHaveTextContent('Server unreachable')
    fireEvent.click(screen.getByRole('button', { name: /retry/i }))
    expect(onRetry).toHaveBeenCalledTimes(1)
  })

  it('renders skeleton placeholders while loading without data', () => {
    const { container } = render(
      <SummaryPanel summary={null} loading={true} error={null} onRetry={() => {}} />,
    )

    expect(container.querySelectorAll('.skeleton-card').length).toBeGreaterThan(0)
  })
})
