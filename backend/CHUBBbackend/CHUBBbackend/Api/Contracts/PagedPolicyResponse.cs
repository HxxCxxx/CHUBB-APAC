namespace CHUBBbackend.Api.Contracts;

public class PagedPolicyResponse
{
    public List<PolicyResponse> Items { get; set; } = new();
    public int Page { get; set; }
    public int Size { get; set; }
    public int TotalItems { get; set; }
    public int TotalPages { get; set; }
}
