using CHUBBbackend.Api.Contracts;
using CHUBBbackend.Api.Mapping;
using CHUBBbackend.Domain;
using Xunit;

namespace CHUBBbackend.Tests.Api;

public class PolicyMapperTests
{
    [Fact]
    public void ToResponse_Policy_CopiesAllFields()
    {
        var policy = new Policy
        {
            Id = Guid.NewGuid(),
            PolicyNumber = "POL-123456",
            PolicyholderName = "Grace Tan",
            LineOfBusiness = Policy.LineOfBusinessChoices.AccidentAndHealth,
            Status = Policy.StatusChoices.Pending,
            PremiumAmount = 42000m,
            Currency = "HKD",
            EffectiveDate = new DateOnly(2026, 3, 1),
            ExpiryDate = new DateOnly(2027, 3, 1),
            Region = "Hong Kong",
            Underwriter = "S. Lim",
            FlaggedForReview = true,
            CreatedAt = new DateTime(2026, 2, 20, 9, 0, 0, DateTimeKind.Utc),
            UpdatedAt = new DateTime(2026, 2, 21, 14, 30, 0, DateTimeKind.Utc)
        };

        PolicyResponse response = PolicyMapper.ToResponse(policy);

        Assert.Equal(policy.Id, response.Id);
        Assert.Equal(policy.PolicyNumber, response.PolicyNumber);
        Assert.Equal(policy.PolicyholderName, response.PolicyholderName);
        Assert.Equal(policy.LineOfBusiness, response.LineOfBusiness);
        Assert.Equal(policy.Status, response.Status);
        Assert.Equal(policy.PremiumAmount, response.PremiumAmount);
        Assert.Equal(policy.Currency, response.Currency);
        Assert.Equal(policy.EffectiveDate, response.EffectiveDate);
        Assert.Equal(policy.ExpiryDate, response.ExpiryDate);
        Assert.Equal(policy.Region, response.Region);
        Assert.Equal(policy.Underwriter, response.Underwriter);
        Assert.Equal(policy.FlaggedForReview, response.FlaggedForReview);
        Assert.Equal(policy.CreatedAt, response.CreatedAt);
        Assert.Equal(policy.UpdatedAt, response.UpdatedAt);
    }

    private static Policy MakeMinimalPolicy(string number) => new()
    {
        Id = Guid.NewGuid(),
        PolicyNumber = number,
        PolicyholderName = "A",
        LineOfBusiness = Policy.LineOfBusinessChoices.Marine,
        Status = Policy.StatusChoices.Active,
        PremiumAmount = 1000m,
        Currency = "USD",
        EffectiveDate = new DateOnly(2026, 1, 1),
        ExpiryDate = new DateOnly(2027, 1, 1),
        Region = "Japan",
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow
    };

    [Fact]
    public void ToResponse_PagedResult_MapsItemsAndPagingMetadata()
    {
        var paged = new PagedResult<Policy>
        {
            Items = new List<Policy> { MakeMinimalPolicy("POL-000001") },
            Page = 2,
            Size = 10,
            TotalItems = 15,
            TotalPages = 2
        };

        PagedPolicyResponse response = PolicyMapper.ToResponse(paged);

        Assert.Single(response.Items);
        Assert.Equal("POL-000001", response.Items[0].PolicyNumber);
        Assert.Equal(2, response.Page);
        Assert.Equal(10, response.Size);
        Assert.Equal(15, response.TotalItems);
        Assert.Equal(2, response.TotalPages);
    }

    [Fact]
    public void ToFilter_ParsesValidStatusAndLineOfBusiness()
    {
        var query = new PolicyListQueryParameters
        {
            Status = "active",
            LineOfBusiness = "A&H",
            Region = "Thailand",
            Search = "Tan"
        };

        PolicyFilter filter = PolicyMapper.ToFilter(query);

        Assert.Equal(Policy.StatusChoices.Active, filter.Status);
        Assert.Equal(Policy.LineOfBusinessChoices.AccidentAndHealth, filter.LineOfBusiness);
        Assert.Equal("Thailand", filter.Region);
        Assert.Equal("Tan", filter.Search);
    }

    [Fact]
    public void ToFilter_LeavesEnumsNullWhenQueryValuesAreInvalidOrMissing()
    {
        var query = new PolicyListQueryParameters { Status = "not-a-status", LineOfBusiness = null };

        PolicyFilter filter = PolicyMapper.ToFilter(query);

        Assert.Null(filter.Status);
        Assert.Null(filter.LineOfBusiness);
    }

    [Fact]
    public void ToSort_DelegatesToPolicySortParse()
    {
        var query = new PolicyListQueryParameters { Sort = "premiumAmount,desc" };

        PolicySort sort = PolicyMapper.ToSort(query);

        Assert.Equal(PolicySortField.PremiumAmount, sort.Field);
        Assert.True(sort.Descending);
    }
}
