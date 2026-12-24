namespace DiabetesChatbot.Infrastructure.Options;

public enum AiProvider
{
    /// <summary>Modèle local, réponses fondées sur la base de connaissances (RAG).</summary>
    Ollama,

    /// <summary>API Google Gemini. Sans clé, le mode démonstration est utilisé.</summary>
    Gemini,

    /// <summary>Réponse fixe, sans aucun service externe.</summary>
    Demo
}

public class AiOptions
{
    public const string SectionName = "Ai";

    public AiProvider Provider { get; init; } = AiProvider.Ollama;
}
