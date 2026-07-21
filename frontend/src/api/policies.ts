import { request } from './client'
import type { PagedResult, Policy, PolicySummary } from '../types'

const BASE = '/api/v1/policies'

export function getPolicies(search: string, signal?: AbortSignal): Promise<PagedResult<Policy>> {
  return request<PagedResult<Policy>>(`${BASE}?${search}`, { signal })
}

export function getPolicySummary(search: string, signal?: AbortSignal): Promise<PolicySummary> {
  return request<PolicySummary>(search ? `${BASE}/summary?${search}` : `${BASE}/summary`, { signal })
}

export function flagPolicies(ids: string[], flag: boolean): Promise<boolean> {
  return request<boolean>(`${BASE}/flag`, {
    method: 'PATCH',
    body: JSON.stringify({ ids, flag }),
  })
}
