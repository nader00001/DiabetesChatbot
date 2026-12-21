using DiabetesChatbot.Domain.Entities;

namespace DiabetesChatbot.Application.Common.Interfaces;

/// <summary>
/// Port to the language model. The Application layer only knows this contract;
/// the concrete provider (Gemini, placeholder...) lives in Infrastructure.
/// </summary>
public interface IAiChatService
{
    Task<AiChatResult> GenerateResponseAsync(string question, Patient patient, CancellationToken cancellationToken = default);
}

public sealed record AiChatResult(
    string Response,
    string Intention,
    double Confidence,
    bool Emergency,
    string[] Sources);
