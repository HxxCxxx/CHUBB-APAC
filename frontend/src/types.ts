export type PolicyStatus = 'Active' | 'Expired' | 'Pending' | 'Cancelled'
export type LineOfBusiness = 'Property' | 'Casualty' | 'A&H' | 'Marine'

export interface Policy {
  id: string
  policyNumber: string
  policyholderName: string
  lineOfBusiness: LineOfBusiness
  status: PolicyStatus
  premiumAmount: number
  currency: string
  effectiveDate: string
  expiryDate: string
  region: string
  underwriter: string | null
  flaggedForReview: boolean
  createdAt: string
  updatedAt: string
}

export interface PagedResult<T> {
  items: T[]
  page: number
  size: number
  totalItems: number
  totalPages: number
}

export interface PolicySummary {
  totalPolicies: number
  countsByStatus: Record<string, number>
  totalPremiumByLineOfBusiness: Record<string, number>
  expiringSoonCount: number
  expiringSoonWindowDays: number
}

export interface PolicyListQuery {
  page: number
  size: number
  sort: string
  status: string
  lineOfBusiness: string
  region: string
  effectiveDateFrom: string
  effectiveDateTo: string
  search: string
}

export type PolicyFilterKey =
  | 'status'
  | 'lineOfBusiness'
  | 'region'
  | 'effectiveDateFrom'
  | 'effectiveDateTo'
  | 'search'
