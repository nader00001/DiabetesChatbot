using DiabetesChatbot.Domain.Entities;

namespace DiabetesChatbot.Application.Common.Interfaces;

public interface IAiChatService
{
    Task<AiChatResult> GenerateResponseAsync(string question, Patient patient, CancellationToken cancellationToken = default);
}

public sealed record AiChatResult(
    string Response,
    string Intention,
    double Confidence,
    bool Emergency,
    int? SourcePage = null);
