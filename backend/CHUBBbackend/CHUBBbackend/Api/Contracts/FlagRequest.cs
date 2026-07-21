using System.ComponentModel.DataAnnotations;

namespace CHUBBbackend.Api.Contracts;

public class FlagRequest
{
    [Required]
    public List<Guid> Ids { get; set; } = new();

    [Required]
    public bool Flag { get; set; }
}
