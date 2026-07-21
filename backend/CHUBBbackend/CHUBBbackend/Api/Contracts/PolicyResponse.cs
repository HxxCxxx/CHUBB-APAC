using System.Text.Json.Serialization;
using CHUBBbackend.Api.Contracts.Converters;
using CHUBBbackend.Domain;

namespace CHUBBbackend.Api.Contracts;

// Wire format for a policy. Deliberately separate from Domain.Policy so that a
// database schema change doesn't automatically become an API contract change (see
// openapi.yaml) - Api/Mapping/PolicyMapper.cs is the only place that has to change
// if the two ever diverge.
public class PolicyResponse
{
    public Guid Id { get; set; }
    public string PolicyNumber { get; set; } = "";
    public string PolicyholderName { get; set; } = "";

    [JsonConverter(typeof(LineOfBusinessJsonConverter))]
    public Policy.LineOfBusinessChoices LineOfBusiness { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Policy.StatusChoices Status { get; set; }

    public decimal PremiumAmount { get; set; }
    public string Currency { get; set; } = "";
    public DateOnly EffectiveDate { get; set; }
    public DateOnly ExpiryDate { get; set; }
    public string Region { get; set; } = "";
    public string? Underwriter { get; set; }
    public bool FlaggedForReview { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
