namespace DiabetesChatbot.Infrastructure.Options;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Secret { get; init; } = string.Empty;
    public string Issuer { get; init; } = "DiabetesChatbot";
    public string Audience { get; init; } = "DiabetesChatbot.Clients";
    public int ExpiryMinutes { get; init; } = 60 * 24;
}
