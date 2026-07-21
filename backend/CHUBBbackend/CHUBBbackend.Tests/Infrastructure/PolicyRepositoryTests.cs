using CHUBBbackend.Domain;
using CHUBBbackend.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CHUBBbackend.Tests.Infrastructure;

// Uses the EF Core InMemory provider against the real ChubbApacContext / OnModelCreating,
// so these exercise the actual filter/sort/aggregation LINQ in PolicyRepository, not a
// re-implementation of it. Relational-only metadata (check constraints, HasDefaultValueSql)
// isn't enforced by the InMemory provider - it's simply ignored - so every row below sets
// its own values rather than relying on database defaults.
public class PolicyRepositoryTests
{
    private static ChubbApacContext CreateContext()
    {
        DbContextOptions<ChubbApacContext> options = new DbContextOptionsBuilder<ChubbApacContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ChubbApacContext(options);
    }

    private static Policy MakePolicy(
        string number,
        Policy.StatusChoices status = Policy.StatusChoices.Active,
        Policy.LineOfBusinessChoices lineOfBusiness = Policy.LineOfBusinessChoices.Property,
        string region = "Singapore",
        decimal premium = 10000m,
        DateOnly? effectiveDate = null,
        DateOnly? expiryDate = null,
        string policyholderName = "Test Holder",
        string? underwriter = "A. Nair") => new()
    {
        Id = Guid.NewGuid(),
        PolicyNumber = number,
        PolicyholderName = policyholderName,
        LineOfBusiness = lineOfBusiness,
        Status = status,
        PremiumAmount = premium,
        Currency = "SGD",
        EffectiveDate = effectiveDate ?? new DateOnly(2026, 1, 1),
        ExpiryDate = expiryDate ?? new DateOnly(2027, 1, 1),
        Region = region,
        Underwriter = underwriter,
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow
    };

    [Fact]
    public async Task QueryAsync_FiltersByStatus()
    {
        await using ChubbApacContext context = CreateContext();
        context.Policies.AddRange(
            MakePolicy("POL-000001", status: Policy.StatusChoices.Active),
            MakePolicy("POL-000002", status: Policy.StatusChoices.Expired));
        await context.SaveChangesAsync();

        var repository = new PolicyRepository(context);
        PolicyFilter filter = PolicyFilter.None with { Status = Policy.StatusChoices.Active };

        (IReadOnlyList<Policy> items, int total) = await repository.QueryAsync(
            filter, PolicySort.Default, page: 1, size: 20);

        Assert.Equal(1, total);
        Assert.Equal("POL-000001", Assert.Single(items).PolicyNumber);
    }

    [Fact]
    public async Task QueryAsync_SearchMatchesPolicyNumberPolicyholderNameAndUnderwriter()
    {
        await using ChubbApacContext context = CreateContext();
        context.Policies.AddRange(
            MakePolicy("POL-100001", policyholderName: "Grace Tan", underwriter: "A. Nair"),
            MakePolicy("POL-100002", policyholderName: "Daniel Ong", underwriter: "W. Zhao"),
            MakePolicy("POL-100003", policyholderName: "Someone Else", underwriter: "Grace Specialist"));
        await context.SaveChangesAsync();

        var repository = new PolicyRepository(context);
        PolicyFilter filter = PolicyFilter.None with { Search = "Grace" };

        (IReadOnlyList<Policy> items, int total) = await repository.QueryAsync(
            filter, PolicySort.Default, page: 1, size: 20);

        Assert.Equal(2, total);
        Assert.Contains(items, p => p.PolicyNumber == "POL-100001");
        Assert.Contains(items, p => p.PolicyNumber == "POL-100003");
    }

    [Fact]
    public async Task QueryAsync_FiltersByEffectiveDateRange()
    {
        await using ChubbApacContext context = CreateContext();
        context.Policies.AddRange(
            MakePolicy("POL-200001", effectiveDate: new DateOnly(2025, 1, 1), expiryDate: new DateOnly(2026, 1, 1)),
            MakePolicy("POL-200002", effectiveDate: new DateOnly(2026, 6, 1), expiryDate: new DateOnly(2027, 6, 1)),
            MakePolicy("POL-200003", effectiveDate: new DateOnly(2027, 1, 1), expiryDate: new DateOnly(2028, 1, 1)));
        await context.SaveChangesAsync();

        var repository = new PolicyRepository(context);
        PolicyFilter filter = PolicyFilter.None with
        {
            EffectiveDateFrom = new DateOnly(2026, 1, 1),
            EffectiveDateTo = new DateOnly(2026, 12, 31)
        };

        (IReadOnlyList<Policy> items, int total) = await repository.QueryAsync(
            filter, PolicySort.Default, page: 1, size: 20);

        Assert.Equal(1, total);
        Assert.Equal("POL-200002", Assert.Single(items).PolicyNumber);
    }

    [Fact]
    public async Task QueryAsync_SortsDescendingByPremiumAmount()
    {
        await using ChubbApacContext context = CreateContext();
        context.Policies.AddRange(
            MakePolicy("POL-300001", premium: 1000m),
            MakePolicy("POL-300002", premium: 5000000m),
            MakePolicy("POL-300003", premium: 250000m));
        await context.SaveChangesAsync();

        var repository = new PolicyRepository(context);
        var sort = new PolicySort(PolicySortField.PremiumAmount, Descending: true);

        (IReadOnlyList<Policy> items, _) = await repository.QueryAsync(
            PolicyFilter.None, sort, page: 1, size: 20);

        Assert.Equal(
            new[] { "POL-300002", "POL-300003", "POL-300001" },
            items.Select(p => p.PolicyNumber));
    }

    [Fact]
    public async Task QueryAsync_PagesResultsWithSkipAndTake()
    {
        await using ChubbApacContext context = CreateContext();
        context.Policies.AddRange(Enumerable.Range(1, 25).Select(i => MakePolicy($"POL-{i:000000}")));
        await context.SaveChangesAsync();

        var repository = new PolicyRepository(context);

        (IReadOnlyList<Policy> page1, int total) = await repository.QueryAsync(
            PolicyFilter.None, PolicySort.Default, page: 1, size: 10);
        (IReadOnlyList<Policy> page3, _) = await repository.QueryAsync(
            PolicyFilter.None, PolicySort.Default, page: 3, size: 10);

        Assert.Equal(25, total);
        Assert.Equal(10, page1.Count);
        Assert.Equal(5, page3.Count);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNullWhenMissing()
    {
        await using ChubbApacContext context = CreateContext();
        var repository = new PolicyRepository(context);

        Policy? result = await repository.GetByIdAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task SetFlaggedAsync_UpdatesOnlyTheRequestedPoliciesAndTouchesUpdatedAt()
    {
        await using ChubbApacContext context = CreateContext();
        Policy target = MakePolicy("POL-400001");
        Policy untouched = MakePolicy("POL-400002");
        target.UpdatedAt = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        untouched.UpdatedAt = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        context.Policies.AddRange(target, untouched);
        await context.SaveChangesAsync();

        var repository = new PolicyRepository(context);
        int updatedCount = await repository.SetFlaggedAsync(new[] { target.Id }, flag: true);

        Assert.Equal(1, updatedCount);

        List<Policy> reloaded = await context.Policies.AsNoTracking().ToListAsync();
        Assert.True(reloaded.Single(p => p.Id == target.Id).FlaggedForReview);
        Assert.True(reloaded.Single(p => p.Id == target.Id).UpdatedAt > new DateTime(2020, 1, 1));
        Assert.False(reloaded.Single(p => p.Id == untouched.Id).FlaggedForReview);
    }

    [Fact]
    public async Task GetSummaryAsync_CountsAllStatusesAndLinesOfBusinessEvenWhenZero()
    {
        await using ChubbApacContext context = CreateContext();
        context.Policies.Add(MakePolicy(
            "POL-500001",
            status: Policy.StatusChoices.Active,
            lineOfBusiness: Policy.LineOfBusinessChoices.Marine,
            premium: 20000m));
        await context.SaveChangesAsync();

        var repository = new PolicyRepository(context);
        PolicySummary summary = await repository.GetSummaryAsync(PolicyFilter.None, expiringSoonWindowDays: 30);

        Assert.Equal(1, summary.TotalPolicies);
        Assert.Equal(4, summary.CountsByStatus.Count); // Active, Expired, Pending, Cancelled all present
        Assert.Equal(1, summary.CountsByStatus["Active"]);
        Assert.Equal(0, summary.CountsByStatus["Expired"]);
        Assert.Equal(4, summary.TotalPremiumByLineOfBusiness.Count); // Property, Casualty, A&H, Marine
        Assert.Equal(20000m, summary.TotalPremiumByLineOfBusiness["Marine"]);
    }

    [Fact]
    public async Task GetSummaryAsync_CountsPoliciesExpiringWithinTheWindow()
    {
        await using ChubbApacContext context = CreateContext();
        DateOnly today = DateOnly.FromDateTime(DateTime.UtcNow.Date);

        context.Policies.AddRange(
            MakePolicy( // within window
                "POL-600001",
                status: Policy.StatusChoices.Active,
                effectiveDate: today.AddDays(10).AddYears(-1),
                expiryDate: today.AddDays(10)),
            MakePolicy( // outside window
                "POL-600002",
                status: Policy.StatusChoices.Active,
                effectiveDate: today.AddDays(90).AddYears(-1),
                expiryDate: today.AddDays(90)),
            MakePolicy( // within window but wrong status
                "POL-600003",
                status: Policy.StatusChoices.Expired,
                effectiveDate: today.AddDays(5).AddYears(-1),
                expiryDate: today.AddDays(5)));
        await context.SaveChangesAsync();

        var repository = new PolicyRepository(context);
        PolicySummary summary = await repository.GetSummaryAsync(PolicyFilter.None, expiringSoonWindowDays: 30);

        Assert.Equal(1, summary.ExpiringSoonCount);
    }
}
