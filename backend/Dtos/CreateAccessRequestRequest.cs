using System.ComponentModel.DataAnnotations;

namespace Backend.Dtos;

public sealed class CreateAccessRequestRequest
{
    [Required]
    [StringLength(80, MinimumLength = 5)]
    public string Purpose { get; set; } = string.Empty;

    [Range(typeof(long), "1", "9223372036854775807")]
    public long ContourId { get; set; }

    [Required]
    [StringLength(500, MinimumLength = 10)]
    public string Justification { get; set; } = string.Empty;
}
