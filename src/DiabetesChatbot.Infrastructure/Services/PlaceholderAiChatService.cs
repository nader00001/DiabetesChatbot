using DiabetesChatbot.Application.Common.Interfaces;
using DiabetesChatbot.Domain.Entities;

namespace DiabetesChatbot.Infrastructure.Services;

/// <summary>
/// Temporary implementation so the API can run before Gemini/PDF integration is added.
/// </summary>
public sealed class PlaceholderAiChatService : IAiChatService
{
    public Task<AiChatResult> GenerateResponseAsync(string question, Patient patient, CancellationToken cancellationToken = default)
    {
        var response = "ربي يحفظك. هذه نسخة de démonstration du chatbot. L'intégration Gemini + base médicale sera branchée ici.";
        return Task.FromResult(new AiChatResult(response, "general", 0.30, false));
    }
}
