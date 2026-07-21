namespace CHUBBbackend.Domain;

public enum PolicySortField
{
    PolicyNumber,
    PolicyholderName,
    LineOfBusiness,
    Status,
    PremiumAmount,
    EffectiveDate,
    ExpiryDate,
    Region,
    CreatedAt
}

// Framework-agnostic sort criteria, parsed from the "field,direction" query string
// format (e.g. "premiumAmount,desc") by the API layer.
public sealed record PolicySort(PolicySortField Field, bool Descending)
{
    public static readonly PolicySort Default = new(PolicySortField.PolicyNumber, Descending: false);

    public static PolicySort Parse(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return Default;

        string[] parts = raw.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0)
            return Default;

        bool descending = parts.Length > 1 && parts[1].Equals("desc", StringComparison.OrdinalIgnoreCase);

        // An unrecognized field name still falls back to PolicyNumber, same as the
        // original inline switch did - but the requested direction is preserved.
        PolicySortField field = Enum.TryParse<PolicySortField>(parts[0], ignoreCase: true, out var parsed)
            ? parsed
            : PolicySortField.PolicyNumber;

        return new PolicySort(field, descending);
    }
}
