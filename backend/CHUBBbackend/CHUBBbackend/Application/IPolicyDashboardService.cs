using CHUBBbackend.Domain;

namespace CHUBBbackend.Application;

public interface IPolicyDashboardService
{
    Task<PagedResult<Policy>> GetPoliciesAsync(
        PolicyFilter filter, PolicySort sort, int page, int size, CancellationToken cancellationToken = default);

    Task<Policy?> GetPolicyByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> FlagPoliciesAsync(IReadOnlyCollection<Guid> ids, bool flag, CancellationToken cancellationToken = default);

    Task<PolicySummary> GetSummaryAsync(PolicyFilter filter, CancellationToken cancellationToken = default);
}
