using MediatR;
using DiabetesChatbot.Application.Common.Exceptions;
using DiabetesChatbot.Application.Common.Interfaces;
using DiabetesChatbot.Application.Common.Services;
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
    public const string EmergencyAdvice =
        "⚠️ Vos symptômes peuvent indiquer une urgence. Contrôlez votre glycémie immédiatement, " +
        "prenez 15 g de sucre rapide en cas d'hypoglycémie et appelez le SAMU (190 en Tunisie, 15 en France) " +
        "si les symptômes persistent ou si la personne est inconsciente.";

    public async Task<ChatResult> Handle(SendMessageCommand request, CancellationToken cancellationToken)
    {
        var patient = await patients.GetByIdAsync(request.PatientId, cancellationToken)
            ?? throw new NotFoundException("Patient", request.PatientId);

        var conversation = await GetOrCreateConversationAsync(request, cancellationToken);

        conversation.AddMessage(new Message(conversation.Id, MessageRole.User, request.Question));

        var result = await ai.GenerateResponseAsync(request.Question, patient, cancellationToken);

        // The rule-based detector is a safety net on top of the model: an emergency is never downgraded.
        var emergency = result.Emergency || EmergencyDetector.IsEmergency(request.Question);
        var response = emergency && !result.Emergency
            ? $"{EmergencyAdvice}\n\n{result.Response}"
            : result.Response;
        var intention = emergency && result.Intention == "general" ? "urgence" : result.Intention;

        conversation.AddMessage(new Message(conversation.Id, MessageRole.Bot, response));
        await conversations.SaveChangesAsync(cancellationToken);

        return new ChatResult(
            conversation.Id,
            response,
            intention,
            ExtractCategories(intention),
            result.Confidence,
            emergency,
            result.Sources,
            DateTime.UtcNow);
    }

    private async Task<Conversation> GetOrCreateConversationAsync(SendMessageCommand request, CancellationToken cancellationToken)
    {
        if (request.SessionId is { } sessionId)
        {
            var existing = await conversations.GetByIdAsync(sessionId, request.PatientId, cancellationToken);
            if (existing is not null)
                return existing;
        }

        var conversation = new Conversation(request.PatientId);
        await conversations.AddAsync(conversation, cancellationToken);
        return conversation;
    }

    internal static string[] ExtractCategories(string intention) => intention.ToLowerInvariant() switch
    {
        "hypoglycemie" or "hyperglycemie" => ["urgence", "traitement"],
        "urgence" => ["urgence"],
        "nutrition" => ["nutrition", "style_vie"],
        "traitement" => ["traitement", "medicament"],
        "activite_physique" => ["style_vie"],
        _ => ["general"]
    };
}
