using DiabetesChatbot.Application.Common.Interfaces;
using DiabetesChatbot.Domain.Entities;

namespace DiabetesChatbot.Infrastructure.Ai;

/// <summary>
/// Réponse fixe du mode démonstration : permet de lancer l'API sans aucun service d'IA.
/// </summary>
public class PlaceholderAiChatService : IAiChatService
{
    public Task<AiChatResult> GenerateResponseAsync(string question, Patient patient, CancellationToken cancellationToken = default)
    {
        const string response =
            "Mode démonstration : configurez Ollama ou Gemini (Ai:Provider) pour obtenir des réponses générées par l'IA. " +
            "En cas de doute sur votre traitement, consultez votre médecin.";

        return Task.FromResult(new AiChatResult(response, "general", 0.3, false, ["Mode démonstration"]));
    }
}
