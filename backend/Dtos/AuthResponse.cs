using Backend.Models;

namespace Backend.Dtos;

public sealed class AuthResponse
{
    public string Token { get; init; } = string.Empty;

    public DateTimeOffset ExpiresAt { get; init; }

    public AuthUserResponse User { get; init; } = new();

    public static AuthResponse Create(
        string token,
        DateTimeOffset expiresAt,
        User user)
    {
        return new AuthResponse
        {
            Token = token,
            ExpiresAt = expiresAt,
            User = AuthUserResponse.FromUser(user),
        };
    }
}

public sealed class AuthUserResponse
{
    public long Id { get; init; }

    public string Login { get; init; } = string.Empty;

    public string FullName { get; init; } = string.Empty;

    public string Role { get; init; } = string.Empty;

    public static AuthUserResponse FromUser(User user)
    {
        return new AuthUserResponse
        {
            Id = user.Id,
            Login = user.Login,
            FullName = user.FullName,
            Role = user.Role,
        };
    }
}
