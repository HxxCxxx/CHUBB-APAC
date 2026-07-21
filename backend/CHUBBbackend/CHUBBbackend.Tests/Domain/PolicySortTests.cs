using CHUBBbackend.Domain;
using Xunit;

namespace CHUBBbackend.Tests.Domain;

public class PolicySortTests
{
    [Fact]
    public void Parse_NullOrBlank_ReturnsDefault()
    {
        Assert.Equal(PolicySort.Default, PolicySort.Parse(null));
        Assert.Equal(PolicySort.Default, PolicySort.Parse(""));
        Assert.Equal(PolicySort.Default, PolicySort.Parse("   "));
    }

    [Theory]
    [InlineData("premiumAmount,desc", PolicySortField.PremiumAmount, true)]
    [InlineData("premiumAmount,asc", PolicySortField.PremiumAmount, false)]
    [InlineData("effectiveDate", PolicySortField.EffectiveDate, false)]
    [InlineData("PolicyholderName,DESC", PolicySortField.PolicyholderName, true)]
    public void Parse_RecognizesFieldAndDirectionCaseInsensitively(
        string raw, PolicySortField expectedField, bool expectedDescending)
    {
        var sort = PolicySort.Parse(raw);

        Assert.Equal(expectedField, sort.Field);
        Assert.Equal(expectedDescending, sort.Descending);
    }

    [Fact]
    public void Parse_UnknownField_FallsBackToPolicyNumberButKeepsDirection()
    {
        var sort = PolicySort.Parse("notARealField,desc");

        Assert.Equal(PolicySortField.PolicyNumber, sort.Field);
        Assert.True(sort.Descending);
    }
}
