using CHUBBbackend.Application.Abstractions;
using CHUBBbackend.Domain;

namespace CHUBBbackend.Tests.Application;

// Hand-written test double instead of a mocking library - keeps the test project's
// dependency surface small and makes exactly what's being stubbed explicit.
internal class FakePolicyRepository : IPolicyRepository
{
    public List<Policy> Policies { get; } = new();

    public (PolicyFilter Filter, PolicySort Sort, int Page, int Size)? LastQueryCall { get; private set; }
    public IReadOnlyCollection<Guid>? LastFlaggedIds { get; private set; }
    public bool? LastFlagValue { get; private set; }
    public bool ThrowOnSetFlagged { get; set; }

    public Task<(IReadOnlyList<Policy> Items, int TotalCount)> QueryAsync(
        PolicyFilter filter, PolicySort sort, int page, int size, CancellationToken cancellationToken = default)
    {
        LastQueryCall = (filter, sort, page, size);

        List<Policy> items = Policies
            .Skip((page - 1) * size)
            .Take(size)
            .ToList();

        return Task.FromResult<(IReadOnlyList<Policy>, int)>((items, Policies.Count));
    }

    public Task<Policy?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(Policies.FirstOrDefault(p => p.Id == id));

    public Task<int> SetFlaggedAsync(
        IReadOnlyCollection<Guid> ids, bool flag, CancellationToken cancellationToken = default)
    {
        if (ThrowOnSetFlagged)
            throw new InvalidOperationException("Simulated repository failure.");

        LastFlaggedIds = ids;
        LastFlagValue = flag;

        int count = 0;
        foreach (Policy policy in Policies.Where(p => ids.Contains(p.Id)))
        {
            policy.FlaggedForReview = flag;
            count++;
        }

        return Task.FromResult(count);
    }

    public Task<PolicySummary> GetSummaryAsync(
        PolicyFilter filter, int expiringSoonWindowDays, CancellationToken cancellationToken = default) =>
        Task.FromResult(new PolicySummary
        {
            TotalPolicies = Policies.Count,
            ExpiringSoonWindowDays = expiringSoonWindowDays
        });
}
