using CHUBBbackend.Application.Abstractions;
using CHUBBbackend.Domain;

namespace CHUBBbackend.Application;

// Orchestrates policy queries against the repository abstraction. Owns the business
// rules that don't belong to persistence (paging bounds, the "expiring soon" window)
// but never touches EF Core or SQL Server directly - that's Infrastructure's job.
public class PolicyDashboardService : IPolicyDashboardService
{
    private const int ExpiringSoonWindowDays = 30;
    private const int MaxPageSize = 100;

    private readonly IPolicyRepository _repository;

    public PolicyDashboardService(IPolicyRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResult<Policy>> GetPoliciesAsync(
        PolicyFilter filter, PolicySort sort, int page, int size, CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        size = Math.Clamp(size, 1, MaxPageSize);

        var (items, totalItems) = await _repository.QueryAsync(filter, sort, page, size, cancellationToken);

        return new PagedResult<Policy>
        {
            Items = items.ToList(),
            Page = page,
            Size = size,
            TotalItems = totalItems,
            TotalPages = (int)Math.Ceiling(totalItems / (double)size)
        };
    }

    public Task<Policy?> GetPolicyByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _repository.GetByIdAsync(id, cancellationToken);

    public async Task<bool> FlagPoliciesAsync(
        IReadOnlyCollection<Guid> ids, bool flag, CancellationToken cancellationToken = default)
    {
        try
        {
            await _repository.SetFlaggedAsync(ids, flag, cancellationToken);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public Task<PolicySummary> GetSummaryAsync(PolicyFilter filter, CancellationToken cancellationToken = default) =>
        _repository.GetSummaryAsync(filter, ExpiringSoonWindowDays, cancellationToken);
}
