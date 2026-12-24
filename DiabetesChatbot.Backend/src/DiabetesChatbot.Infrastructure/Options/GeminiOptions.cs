namespace DiabetesChatbot.Infrastructure.Options;

public class GeminiOptions
{
    public const string SectionName = "Gemini";

    /// <summary>Clé créée dans Google AI Studio. Vide : le mode démonstration est utilisé.</summary>
    public string ApiKey { get; init; } = string.Empty;
    public string Model { get; init; } = "gemini-2.0-flash";
    public string BaseUrl { get; init; } = "https://generativelanguage.googleapis.com/v1beta/";
    public int TimeoutSeconds { get; init; } = 30;
}
