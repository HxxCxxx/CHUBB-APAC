namespace CHUBBbackend.Api.Contracts;

// Raw shape of the query string for GET /api/v1/policies and .../summary.
// Api/Mapping/PolicyMapper.cs translates this into Domain.PolicyFilter / PolicySort.
public class PolicyListQueryParameters
{
    public int Page { get; set; } = 1;
    public int Size { get; set; } = 20;
    public string? Sort { get; set; }
    public string? Status { get; set; }
    public string? LineOfBusiness { get; set; }
    public string? Region { get; set; }
    public DateOnly? EffectiveDateFrom { get; set; }
    public DateOnly? EffectiveDateTo { get; set; }
    public string? Search { get; set; }
}
