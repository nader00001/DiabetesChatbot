using DiabetesChatbot.Domain.Entities;

namespace DiabetesChatbot.Application.Common.Interfaces;

/// <summary>
/// Accès au modèle de langage. La couche Application ne connaît que ce contrat ;
/// les implémentations (Ollama, Gemini, démonstration) sont dans Infrastructure.
/// </summary>
public interface IAiChatService
{
    Task<AiChatResult> GenerateResponseAsync(string question, Patient patient, CancellationToken cancellationToken = default);
}

public record AiChatResult(
    string Response,
    string Intention,
    double Confidence,
    bool Emergency,
    string[] Sources);
