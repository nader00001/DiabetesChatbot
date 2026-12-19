using DiabetesChatbot.Application.Common.Interfaces;
using DiabetesChatbot.Domain.Entities;

namespace DiabetesChatbot.Infrastructure.Services;

/// <summary>
/// Offline implementation used when no Gemini API key is configured,
/// so the API can be run and tested locally without any external dependency.
/// </summary>
public sealed class PlaceholderAiChatService : IAiChatService
{
    public Task<AiChatResult> GenerateResponseAsync(string question, Patient patient, CancellationToken cancellationToken = default)
    {
        const string response =
            "Mode démonstration : configurez la clé Gemini (Gemini:ApiKey) pour obtenir des réponses générées par l'IA. " +
            "En cas de doute sur votre traitement, consultez votre médecin.";

        return Task.FromResult(new AiChatResult(response, "general", 0.3, false, ["Mode démonstration"]));
    }
}
