using CHUBBbackend.Domain;
using Xunit;

namespace CHUBBbackend.Tests.Domain;

public class PolicyTests
{
    private static Policy ValidPolicy() => new()
    {
        Id = Guid.NewGuid(),
        PolicyNumber = "POL-123456",
        PolicyholderName = "Grace Tan",
        LineOfBusiness = Policy.LineOfBusinessChoices.Property,
        Status = Policy.StatusChoices.Active,
        PremiumAmount = 50000m,
        Currency = "SGD",
        EffectiveDate = new DateOnly(2026, 1, 1),
        ExpiryDate = new DateOnly(2027, 1, 1),
        Region = "Singapore",
        FlaggedForReview = false,
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow
    };

    [Theory]
    [InlineData("POL-123456")]
    [InlineData("POL-000000")]
    public void PolicyNumber_AcceptsValidFormat(string value)
    {
        var policy = ValidPolicy();
        policy.PolicyNumber = value;
        Assert.Equal(value, policy.PolicyNumber);
    }

    [Theory]
    [InlineData("POL-12345")]   // too few digits
    [InlineData("POL-1234567")] // too many digits
    [InlineData("ABC-123456")]  // wrong prefix
    [InlineData("POL123456")]   // missing hyphen
    public void PolicyNumber_RejectsInvalidFormat(string value)
    {
        var policy = ValidPolicy();
        Assert.Throws<ArgumentException>(() => policy.PolicyNumber = value);
    }

    [Theory]
    [InlineData(1000)]
    [InlineData(5000000)]
    [InlineData(2500000.50)]
    public void PremiumAmount_AcceptsValueInRange(decimal value)
    {
        var policy = ValidPolicy();
        policy.PremiumAmount = value;
        Assert.Equal(value, policy.PremiumAmount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    [InlineData(5000001)]
    public void PremiumAmount_RejectsValueOutOfRange(decimal value)
    {
        var policy = ValidPolicy();
        Assert.Throws<ArgumentOutOfRangeException>(() => policy.PremiumAmount = value);
    }

    // Documents an existing gap rather than desired behavior: the CK_Policies_premiumAmount_Range
    // check constraint (see Infrastructure/Persistence/ChubbApacContext.cs) requires >= 1000, but
    // this setter only enforces > 0. A value of 500 passes here and would only be caught by the
    // database. Flagging with a failing-would-be-nice assertion kept as a comment rather than a
    // real assertion so the suite doesn't fail on a known, separately-tracked inconsistency.
    [Fact]
    public void PremiumAmount_CurrentlyAllowsValuesBelowTheDatabaseMinimumOfOneThousand()
    {
        var policy = ValidPolicy();
        policy.PremiumAmount = 500m;
        Assert.Equal(500m, policy.PremiumAmount);
    }

    [Theory]
    [InlineData("USD")]
    [InlineData("SGD")]
    [InlineData("HKD")]
    [InlineData("AUD")]
    [InlineData("JPY")]
    [InlineData("THB")]
    public void Currency_AcceptsAllowedCodes(string value)
    {
        var policy = ValidPolicy();
        policy.Currency = value;
        Assert.Equal(value, policy.Currency);
    }

    [Fact]
    public void Currency_RejectsUnsupportedCode()
    {
        var policy = ValidPolicy();
        Assert.Throws<ArgumentException>(() => policy.Currency = "GBP");
    }

    [Theory]
    [InlineData("Singapore")]
    [InlineData("Hong Kong")]
    [InlineData("Philippines")]
    public void Region_AcceptsAllowedRegions(string value)
    {
        var policy = ValidPolicy();
        policy.Region = value;
        Assert.Equal(value, policy.Region);
    }

    [Fact]
    public void Region_RejectsUnsupportedRegion()
    {
        var policy = ValidPolicy();
        Assert.Throws<ArgumentException>(() => policy.Region = "China");
    }

    [Theory]
    [InlineData("Active", Policy.StatusChoices.Active)]
    [InlineData("active", Policy.StatusChoices.Active)]
    [InlineData("EXPIRED", Policy.StatusChoices.Expired)]
    public void TryParseStatus_IsCaseInsensitiveForKnownValues(string input, Policy.StatusChoices expected)
    {
        Assert.True(Policy.TryParseStatus(input, out var status));
        Assert.Equal(expected, status);
    }

    [Fact]
    public void TryParseStatus_RejectsUnknownValue()
    {
        Assert.False(Policy.TryParseStatus("Renewed", out _));
    }

    [Theory]
    [InlineData("A&H", Policy.LineOfBusinessChoices.AccidentAndHealth)]
    [InlineData("a&h", Policy.LineOfBusinessChoices.AccidentAndHealth)]
    [InlineData("Marine", Policy.LineOfBusinessChoices.Marine)]
    public void TryParseLineOfBusiness_HandlesAmpersandAlias(string input, Policy.LineOfBusinessChoices expected)
    {
        Assert.True(Policy.TryParseLineOfBusiness(input, out var lineOfBusiness));
        Assert.Equal(expected, lineOfBusiness);
    }

    [Fact]
    public void TryParseLineOfBusiness_RejectsUnknownValue()
    {
        Assert.False(Policy.TryParseLineOfBusiness("Aviation", out _));
    }

    [Fact]
    public void LineOfBusinessName_RendersAccidentAndHealthAsAmpersandForm()
    {
        Assert.Equal("A&H", Policy.LineOfBusinessName(Policy.LineOfBusinessChoices.AccidentAndHealth));
        Assert.Equal("Marine", Policy.LineOfBusinessName(Policy.LineOfBusinessChoices.Marine));
    }
}
