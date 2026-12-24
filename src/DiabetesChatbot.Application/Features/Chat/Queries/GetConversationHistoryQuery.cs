using DiabetesChatbot.Application.Common.Interfaces;
using DiabetesChatbot.Domain.Entities;
using MediatR;

namespace DiabetesChatbot.Application.Features.Chat.Queries;

public record GetConversationHistoryQuery(Guid PatientId) : IRequest<IReadOnlyList<ConversationDto>>;

public record ConversationDto(Guid Id, DateTime CreatedAt, IReadOnlyList<MessageDto> Messages);

public record MessageDto(Guid Id, string Role, string Content, DateTime CreatedAt);

public class GetConversationHistoryQueryHandler(IConversationRepository conversations)
    : IRequestHandler<GetConversationHistoryQuery, IReadOnlyList<ConversationDto>>
{
    public async Task<IReadOnlyList<ConversationDto>> Handle(GetConversationHistoryQuery request, CancellationToken cancellationToken)
    {
        var history = await conversations.GetHistoryAsync(request.PatientId, cancellationToken);
        return history.Select(ToDto).ToList();
    }

    private static ConversationDto ToDto(Conversation conversation)
    {
        var messages = conversation.Messages
            .OrderBy(m => m.CreatedAt)
            .Select(m => new MessageDto(m.Id, m.Role.ToString().ToUpperInvariant(), m.Content, m.CreatedAt))
            .ToList();

        return new ConversationDto(conversation.Id, conversation.CreatedAt, messages);
    }
}
