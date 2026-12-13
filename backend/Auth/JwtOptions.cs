namespace Backend.Auth;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Key { get; set; } = string.Empty;

    public string Issuer { get; set; } = "VPN Access Requests API";

    public string Audience { get; set; } = "VPN Access Requests Client";

    public int ExpiresMinutes { get; set; } = 60;
}
