using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace CHUBBbackend.Domain;

// Pure domain model: no EF Core, no ASP.NET, no JSON serialization concerns.
// Infrastructure maps this via Fluent API (Infrastructure/Persistence/ChubbApacContext.cs);
// the API layer maps it to Api/Contracts/PolicyResponse.cs for the wire format.
public partial class Policy
{
    private string _policyNumber = "";
    private string _policyholderName = "";
    private decimal _premiumAmount = 0;
    private string _currency = "";
    private string _region = "";

    public enum StatusChoices
    {
        Active,
        Expired,
        Pending,
        Cancelled
    }

    public enum LineOfBusinessChoices
    {
        Property,
        Casualty,
        [Description("A&H")]
        AccidentAndHealth,
        Marine
    }

    private static readonly HashSet<string> Currencies = new()
    {
        "USD", "SGD", "HKD", "AUD", "JPY", "THB"
    };
    private static readonly HashSet<string> Regions = new()
    {
        "Singapore", "Hong Kong", "Australia", "Japan", "Thailand", "Indonesia", "Malaysia", "Philippines"
    };

    public static string LineOfBusinessName(LineOfBusinessChoices lineOfBusiness) =>
        lineOfBusiness == LineOfBusinessChoices.AccidentAndHealth ? "A&H" : lineOfBusiness.ToString();

    public static bool TryParseStatus(string? value, out StatusChoices status) =>
        Enum.TryParse(value, true, out status) && Enum.IsDefined(status);

    public static bool TryParseLineOfBusiness(string? value, out LineOfBusinessChoices lineOfBusiness)
    {
        if (string.Equals(value, "A&H", StringComparison.OrdinalIgnoreCase))
        {
            lineOfBusiness = LineOfBusinessChoices.AccidentAndHealth;
            return true;
        }

        return Enum.TryParse(value, true, out lineOfBusiness) && Enum.IsDefined(lineOfBusiness);
    }

    public Guid Id { get; set; }

    public string PolicyNumber
    {
        get => _policyNumber;
        set => _policyNumber = Regex.IsMatch(value, @"^POL-\d{6}$")
            ? value
            : throw new ArgumentException("Policy number must be in the format POL-XXXXXX (6 digits).");
    }

    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
    public string PolicyholderName
    {
        get => _policyholderName;
        set => _policyholderName = Regex.IsMatch(value, @"^[\p{L}\p{M}\s.'-]+$")
            ? value
            : throw new ArgumentException("Policy number must be in the format POL-XXXXXX (6 digits).");
    }

    public LineOfBusinessChoices LineOfBusiness { get; set; }

    public StatusChoices Status { get; set; }

    public decimal PremiumAmount
    {
        get => _premiumAmount;
        set => _premiumAmount = (value > 0 && value <= 5000000)
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), "Premium amount must be between 0 and 5000000.");
    }

    public string Currency
    {
        get => _currency;
        set => _currency = Currencies.Contains(value)
            ? value
            : throw new ArgumentException($"Invalid currency: {value}. Allowed values are: {string.Join(", ", Currencies)}");
    }

    public DateOnly EffectiveDate { get; set; }

    public DateOnly ExpiryDate { get; set; }

    public string Region
    {
        get => _region;
        set => _region = Regions.Contains(value)
            ? value
            : throw new ArgumentException($"Invalid Region: {value}. Allowed values are: {string.Join(", ", Regions)}");
    }

    public string? Underwriter { get; set; }

    public bool FlaggedForReview { get; set; } = false;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
