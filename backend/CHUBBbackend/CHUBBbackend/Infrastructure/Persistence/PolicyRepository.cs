using CHUBBbackend.Application.Abstractions;
using CHUBBbackend.Domain;
using Microsoft.EntityFrameworkCore;

namespace CHUBBbackend.Infrastructure.Persistence;

// The only place in the codebase that knows about EF Core / SQL Server. Translates
// the framework-agnostic PolicyFilter/PolicySort value objects into an actual query.
// This is exactly the filtering/sorting/aggregation logic that used to live directly
// inside the service layer.
public class PolicyRepository : IPolicyRepository
{
    private readonly ChubbApacContext _context;

    public PolicyRepository(ChubbApacContext context)
    {
        _context = context;
    }

    public async Task<(IReadOnlyList<Policy> Items, int TotalCount)> QueryAsync(
        PolicyFilter filter, PolicySort sort, int page, int size, CancellationToken cancellationToken = default)
    {
        IQueryable<Policy> filtered = ApplyFilters(_context.Policies.AsNoTracking(), filter);

        int totalItems = await filtered.CountAsync(cancellationToken);
        List<Policy> items = await ApplySort(filtered, sort)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(cancellationToken);

        return (items, totalItems);
    }

    public async Task<Policy?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await _context.Policies.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public async Task<int> SetFlaggedAsync(
        IReadOnlyCollection<Guid> ids, bool flag, CancellationToken cancellationToken = default)
    {
        List<Policy> policies = await _context.Policies
            .Where(p => ids.Contains(p.Id))
            .ToListAsync(cancellationToken);

        foreach (Policy policy in policies)
        {
            policy.FlaggedForReview = flag;
            policy.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return policies.Count;
    }

    public async Task<PolicySummary> GetSummaryAsync(
        PolicyFilter filter, int expiringSoonWindowDays, CancellationToken cancellationToken = default)
    {
        IQueryable<Policy> filtered = ApplyFilters(_context.Policies.AsNoTracking(), filter);

        var statusCounts = await filtered
            .GroupBy(p => p.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        var premiumByLineOfBusiness = await filtered
            .GroupBy(p => p.LineOfBusiness)
            .Select(g => new { LineOfBusiness = g.Key, TotalPremium = g.Sum(p => p.PremiumAmount) })
            .ToListAsync(cancellationToken);

        var today = DateOnly.FromDateTime(DateTime.UtcNow.Date);
        var expiryCutoff = today.AddDays(expiringSoonWindowDays);
        var expiringSoonCount = await filtered
            .CountAsync(p => p.Status == Policy.StatusChoices.Active
                && p.ExpiryDate >= today
                && p.ExpiryDate <= expiryCutoff, cancellationToken);

        var summary = new PolicySummary
        {
            TotalPolicies = statusCounts.Sum(s => s.Count),
            ExpiringSoonCount = expiringSoonCount,
            ExpiringSoonWindowDays = expiringSoonWindowDays
        };

        foreach (var status in Enum.GetValues<Policy.StatusChoices>())
            summary.CountsByStatus[status.ToString()] = 0;
        foreach (var group in statusCounts)
            summary.CountsByStatus[group.Status.ToString()] = group.Count;

        foreach (var lineOfBusiness in Enum.GetValues<Policy.LineOfBusinessChoices>())
            summary.TotalPremiumByLineOfBusiness[Policy.LineOfBusinessName(lineOfBusiness)] = 0;
        foreach (var group in premiumByLineOfBusiness)
            summary.TotalPremiumByLineOfBusiness[Policy.LineOfBusinessName(group.LineOfBusiness)] = group.TotalPremium;

        return summary;
    }

    private static IQueryable<Policy> ApplyFilters(IQueryable<Policy> policies, PolicyFilter filter)
    {
        if (filter.Status.HasValue)
            policies = policies.Where(p => p.Status == filter.Status.Value);

        if (filter.LineOfBusiness.HasValue)
            policies = policies.Where(p => p.LineOfBusiness == filter.LineOfBusiness.Value);

        if (!string.IsNullOrWhiteSpace(filter.Region))
            policies = policies.Where(p => p.Region == filter.Region);

        if (filter.EffectiveDateFrom.HasValue)
            policies = policies.Where(p => p.EffectiveDate >= filter.EffectiveDateFrom.Value);

        if (filter.EffectiveDateTo.HasValue)
            policies = policies.Where(p => p.EffectiveDate <= filter.EffectiveDateTo.Value);

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            string term = filter.Search.Trim();
            policies = policies.Where(p =>
                p.PolicyNumber.Contains(term)
                || p.PolicyholderName.Contains(term)
                || (p.Underwriter != null && p.Underwriter.Contains(term)));
        }

        return policies;
    }

    private static IQueryable<Policy> ApplySort(IQueryable<Policy> policies, PolicySort sort) =>
        (sort.Field, sort.Descending) switch
        {
            (PolicySortField.PolicyholderName, false) => policies.OrderBy(p => p.PolicyholderName),
            (PolicySortField.PolicyholderName, true) => policies.OrderByDescending(p => p.PolicyholderName),
            (PolicySortField.LineOfBusiness, false) => policies.OrderBy(p => p.LineOfBusiness),
            (PolicySortField.LineOfBusiness, true) => policies.OrderByDescending(p => p.LineOfBusiness),
            (PolicySortField.Status, false) => policies.OrderBy(p => p.Status),
            (PolicySortField.Status, true) => policies.OrderByDescending(p => p.Status),
            (PolicySortField.PremiumAmount, false) => policies.OrderBy(p => p.PremiumAmount),
            (PolicySortField.PremiumAmount, true) => policies.OrderByDescending(p => p.PremiumAmount),
            (PolicySortField.EffectiveDate, false) => policies.OrderBy(p => p.EffectiveDate),
            (PolicySortField.EffectiveDate, true) => policies.OrderByDescending(p => p.EffectiveDate),
            (PolicySortField.ExpiryDate, false) => policies.OrderBy(p => p.ExpiryDate),
            (PolicySortField.ExpiryDate, true) => policies.OrderByDescending(p => p.ExpiryDate),
            (PolicySortField.Region, false) => policies.OrderBy(p => p.Region),
            (PolicySortField.Region, true) => policies.OrderByDescending(p => p.Region),
            (PolicySortField.CreatedAt, false) => policies.OrderBy(p => p.CreatedAt),
            (PolicySortField.CreatedAt, true) => policies.OrderByDescending(p => p.CreatedAt),
            (_, true) => policies.OrderByDescending(p => p.PolicyNumber),
            (_, false) => policies.OrderBy(p => p.PolicyNumber)
        };
}
