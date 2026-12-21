using MediatR;
using DiabetesChatbot.Application.Common.Interfaces;
using DiabetesChatbot.Domain.Entities;
using DiabetesChatbot.Domain.Enums;

namespace DiabetesChatbot.Application.Features.Chat.Commands;

public sealed record SendMessageCommand(Guid PatientId, string Question, Guid? SessionId) : IRequest<ChatResult>;

public sealed record ChatResult(
    Guid SessionId,
    string Reponse,
    string Intention,
    string[] Categories,
    double Confiance,
    bool Emergency,
    string[] Sources,
    DateTime Timestamp);

public sealed class SendMessageCommandHandler(
    IPatientRepository patients,
    IConversationRepository conversations,
    IAiChatService ai) : IRequestHandler<SendMessageCommand, ChatResult>
{
    public async Task<ChatResult> Handle(SendMessageCommand request, CancellationToken cancellationToken)
    {
        var patient = await patients.GetByIdAsync(request.PatientId, cancellationToken)
            ?? throw new KeyNotFoundException("Patient not found");

        Conversation? conversation = null;
        if (request.SessionId.HasValue)
            conversation = await conversations.GetByIdAsync(request.SessionId.Value, request.PatientId, cancellationToken);

        if (conversation is null)
        {
            conversation = new Conversation(request.PatientId);
            await conversations.AddAsync(conversation, cancellationToken);
        }

        conversation.AddMessage(new Message(conversation.Id, MessageRole.User, request.Question));
        var result = await ai.GenerateResponseAsync(request.Question, patient, cancellationToken);
        conversation.AddMessage(new Message(conversation.Id, MessageRole.Bot, result.Response));
        await conversations.SaveChangesAsync(cancellationToken);

        return new ChatResult(
            conversation.Id,
            result.Response,
            result.Intention,
            ExtractCategories(result.Intention),
            result.Confidence,
            result.Emergency,
            result.SourcePage.HasValue
                ? ["OpenAI", $"Base diabète — page {result.SourcePage.Value}"]
                : ["OpenAI", "Base diabète"],
            DateTime.UtcNow);
    }

    private static string[] ExtractCategories(string intention) => intention.ToLowerInvariant() switch
    {
        "hypoglycemie" or "hyperglycemie" => ["urgence", "traitement"],
        "urgence" => ["urgence"],
        "nutrition" => ["nutrition", "style_vie"],
        "traitement" => ["traitement", "medicament"],
        _ => ["general"]
    };
}
