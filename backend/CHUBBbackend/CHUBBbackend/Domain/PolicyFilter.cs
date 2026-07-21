namespace CHUBBbackend.Domain;

// Framework-agnostic filter criteria for querying policies. Built by the API layer
// (see Api/Mapping/PolicyMapper.cs) from the incoming query string and consumed by
// the repository, which is the only place that knows how to turn it into an actual
// database query.
public sealed record PolicyFilter
{
    public Policy.StatusChoices? Status { get; init; }
    public Policy.LineOfBusinessChoices? LineOfBusiness { get; init; }
    public string? Region { get; init; }
    public DateOnly? EffectiveDateFrom { get; init; }
    public DateOnly? EffectiveDateTo { get; init; }
    public string? Search { get; init; }

    public static readonly PolicyFilter None = new();
}
