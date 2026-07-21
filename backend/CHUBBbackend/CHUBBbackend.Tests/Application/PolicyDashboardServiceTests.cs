using CHUBBbackend.Application;
using CHUBBbackend.Domain;
using Xunit;

namespace CHUBBbackend.Tests.Application;

public class PolicyDashboardServiceTests
{
    private static Policy MakePolicy(string number) => new()
    {
        Id = Guid.NewGuid(),
        PolicyNumber = number,
        PolicyholderName = "Test Holder",
        LineOfBusiness = Policy.LineOfBusinessChoices.Property,
        Status = Policy.StatusChoices.Active,
        PremiumAmount = 10000m,
        Currency = "SGD",
        EffectiveDate = new DateOnly(2026, 1, 1),
        ExpiryDate = new DateOnly(2027, 1, 1),
        Region = "Singapore",
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow
    };

    [Fact]
    public async Task GetPoliciesAsync_ClampsPageToAtLeastOne()
    {
        var repository = new FakePolicyRepository();
        var service = new PolicyDashboardService(repository);

        await service.GetPoliciesAsync(PolicyFilter.None, PolicySort.Default, page: 0, size: 20);

        Assert.Equal(1, repository.LastQueryCall!.Value.Page);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(500, 100)]
    public async Task GetPoliciesAsync_ClampsSizeBetweenOneAndMax(int requestedSize, int expectedSize)
    {
        var repository = new FakePolicyRepository();
        var service = new PolicyDashboardService(repository);

        await service.GetPoliciesAsync(PolicyFilter.None, PolicySort.Default, page: 1, size: requestedSize);

        Assert.Equal(expectedSize, repository.LastQueryCall!.Value.Size);
    }

    [Fact]
    public async Task GetPoliciesAsync_ComputesTotalPagesFromRepositoryCount()
    {
        var repository = new FakePolicyRepository();
        repository.Policies.AddRange(Enumerable.Range(0, 45).Select(i => MakePolicy($"POL-{i:000000}")));
        var service = new PolicyDashboardService(repository);

        var result = await service.GetPoliciesAsync(PolicyFilter.None, PolicySort.Default, page: 1, size: 20);

        Assert.Equal(45, result.TotalItems);
        Assert.Equal(3, result.TotalPages); // ceil(45 / 20)
    }

    [Fact]
    public async Task GetPolicyByIdAsync_DelegatesDirectlyToRepository()
    {
        var repository = new FakePolicyRepository();
        Policy policy = MakePolicy("POL-000001");
        repository.Policies.Add(policy);
        var service = new PolicyDashboardService(repository);

        Policy? found = await service.GetPolicyByIdAsync(policy.Id);

        Assert.Same(policy, found);
    }

    [Fact]
    public async Task GetPolicyByIdAsync_ReturnsNullWhenNotFound()
    {
        var service = new PolicyDashboardService(new FakePolicyRepository());

        Policy? found = await service.GetPolicyByIdAsync(Guid.NewGuid());

        Assert.Null(found);
    }

    [Fact]
    public async Task FlagPoliciesAsync_ReturnsTrueOnSuccessAndUpdatesThePolicy()
    {
        var repository = new FakePolicyRepository();
        Policy policy = MakePolicy("POL-000001");
        repository.Policies.Add(policy);
        var service = new PolicyDashboardService(repository);

        bool result = await service.FlagPoliciesAsync(new[] { policy.Id }, flag: true);

        Assert.True(result);
        Assert.True(policy.FlaggedForReview);
    }

    // Locks in the current (arguably too broad) error handling: any repository failure
    // becomes a bare "false" with no distinction between "nothing matched" and "the
    // database is down". Worth revisiting, but this test at least makes the behavior
    // explicit and intentional rather than an accident nobody noticed.
    [Fact]
    public async Task FlagPoliciesAsync_ReturnsFalseWhenRepositoryThrows()
    {
        var repository = new FakePolicyRepository { ThrowOnSetFlagged = true };
        var service = new PolicyDashboardService(repository);

        bool result = await service.FlagPoliciesAsync(new[] { Guid.NewGuid() }, flag: true);

        Assert.False(result);
    }

    [Fact]
    public async Task GetSummaryAsync_PassesTheConfiguredExpiringSoonWindowToTheRepository()
    {
        var repository = new FakePolicyRepository();
        var service = new PolicyDashboardService(repository);

        PolicySummary summary = await service.GetSummaryAsync(PolicyFilter.None);

        Assert.Equal(30, summary.ExpiringSoonWindowDays);
    }
}
