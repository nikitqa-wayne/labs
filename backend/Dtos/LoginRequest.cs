using System.ComponentModel.DataAnnotations;

namespace Backend.Dtos;

public sealed class LoginRequest
{
    [Required]
    [StringLength(64, MinimumLength = 3)]
    public string Login { get; set; } = string.Empty;

    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Password { get; set; } = string.Empty;
}
