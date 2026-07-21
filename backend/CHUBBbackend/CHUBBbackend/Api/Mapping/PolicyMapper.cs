using CHUBBbackend.Api.Contracts;
using CHUBBbackend.Domain;

namespace CHUBBbackend.Api.Mapping;

// The only place that translates between the wire format (Api/Contracts) and the
// domain model (Domain). Controllers never construct domain objects or DTOs by hand.
public static class PolicyMapper
{
    public static PolicyResponse ToResponse(Policy policy) => new()
    {
        Id = policy.Id,
        PolicyNumber = policy.PolicyNumber,
        PolicyholderName = policy.PolicyholderName,
        LineOfBusiness = policy.LineOfBusiness,
        Status = policy.Status,
        PremiumAmount = policy.PremiumAmount,
        Currency = policy.Currency,
        EffectiveDate = policy.EffectiveDate,
        ExpiryDate = policy.ExpiryDate,
        Region = policy.Region,
        Underwriter = policy.Underwriter,
        FlaggedForReview = policy.FlaggedForReview,
        CreatedAt = policy.CreatedAt,
        UpdatedAt = policy.UpdatedAt
    };

    public static PagedPolicyResponse ToResponse(PagedResult<Policy> paged) => new()
    {
        Items = paged.Items.Select(ToResponse).ToList(),
        Page = paged.Page,
        Size = paged.Size,
        TotalItems = paged.TotalItems,
        TotalPages = paged.TotalPages
    };

    public static PolicySummaryResponse ToResponse(PolicySummary summary) => new()
    {
        TotalPolicies = summary.TotalPolicies,
        CountsByStatus = summary.CountsByStatus,
        TotalPremiumByLineOfBusiness = summary.TotalPremiumByLineOfBusiness,
        ExpiringSoonCount = summary.ExpiringSoonCount,
        ExpiringSoonWindowDays = summary.ExpiringSoonWindowDays
    };

    public static PolicyFilter ToFilter(PolicyListQueryParameters query)
    {
        Policy.StatusChoices? status = Policy.TryParseStatus(query.Status, out var parsedStatus)
            ? parsedStatus
            : null;

        Policy.LineOfBusinessChoices? lineOfBusiness = Policy.TryParseLineOfBusiness(query.LineOfBusiness, out var parsedLob)
            ? parsedLob
            : null;

        return new PolicyFilter
        {
            Status = status,
            LineOfBusiness = lineOfBusiness,
            Region = query.Region,
            EffectiveDateFrom = query.EffectiveDateFrom,
            EffectiveDateTo = query.EffectiveDateTo,
            Search = query.Search
        };
    }

    public static PolicySort ToSort(PolicyListQueryParameters query) => PolicySort.Parse(query.Sort);
}
