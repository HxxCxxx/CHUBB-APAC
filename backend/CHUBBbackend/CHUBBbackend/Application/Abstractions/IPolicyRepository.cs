using CHUBBbackend.Domain;

namespace CHUBBbackend.Application.Abstractions;

// The Application layer's only dependency for reading/writing policies.
// Infrastructure implements this (Infrastructure/Persistence/PolicyRepository.cs);
// Application never references EF Core, DbContext, or anything SQL-Server-specific.
public interface IPolicyRepository
{
    Task<(IReadOnlyList<Policy> Items, int TotalCount)> QueryAsync(
        PolicyFilter filter, PolicySort sort, int page, int size, CancellationToken cancellationToken = default);

    Task<Policy?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<int> SetFlaggedAsync(IReadOnlyCollection<Guid> ids, bool flag, CancellationToken cancellationToken = default);

    Task<PolicySummary> GetSummaryAsync(
        PolicyFilter filter, int expiringSoonWindowDays, CancellationToken cancellationToken = default);
}
