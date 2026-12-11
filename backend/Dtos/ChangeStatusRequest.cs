using System.ComponentModel.DataAnnotations;

namespace Backend.Dtos;

public sealed class ChangeStatusRequest
{
    [Required]
    public string Status { get; set; } = string.Empty;
}
