using Backend.Models;

namespace Backend.Dtos;

public sealed class UserOptionResponse
{
    public long Id { get; init; }

    public string Login { get; init; } = string.Empty;

    public string FullName { get; init; } = string.Empty;

    public string Role { get; init; } = string.Empty;

    public static UserOptionResponse FromUser(User user)
    {
        return new UserOptionResponse
        {
            Id = user.Id,
            Login = user.Login,
            FullName = user.FullName,
            Role = user.Role,
        };
    }
}
