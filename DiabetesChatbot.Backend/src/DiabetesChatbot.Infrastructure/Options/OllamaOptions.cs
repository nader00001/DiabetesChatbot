namespace DiabetesChatbot.Infrastructure.Options;

public class OllamaOptions
{
    public const string SectionName = "Ollama";

    public string BaseUrl { get; init; } = "http://localhost:11434/";
    public string Model { get; init; } = "qwen2.5:7b";
    public string EmbeddingModel { get; init; } = "bge-m3";

    /// <summary>En dessous de ce score (0 à 1), une connaissance est jugée hors sujet et ignorée.</summary>
    public double MinimumSimilarity { get; init; } = 0.4;

    /// <summary>Un modèle local peut être lent, surtout au premier appel.</summary>
    public int TimeoutSeconds { get; init; } = 180;
}
