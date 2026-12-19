namespace DiabetesChatbot.Infrastructure.Options;

public sealed class GeminiOptions
{
    public const string SectionName = "Gemini";

    /// <summary>API key from Google AI Studio. When empty, the placeholder AI service is used.</summary>
    public string ApiKey { get; init; } = string.Empty;
    public string Model { get; init; } = "gemini-2.0-flash";
    public string BaseUrl { get; init; } = "https://generativelanguage.googleapis.com/v1beta/";
    public int TimeoutSeconds { get; init; } = 30;
}
