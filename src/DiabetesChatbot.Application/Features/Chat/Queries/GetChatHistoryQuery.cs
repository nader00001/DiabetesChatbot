using DiabetesChatbot.Application.Common.Interfaces;
using MediatR;

namespace DiabetesChatbot.Application.Features.Chat.Queries;

public sealed record GetChatHistoryQuery(Guid PatientId) : IRequest<IReadOnlyList<ConversationDto>>;

public sealed record ConversationDto(Guid SessionId, DateTime CreatedAt, IReadOnlyList<MessageDto> Messages);

public sealed record MessageDto(string Role, string Content, DateTime CreatedAt);

public sealed class GetChatHistoryQueryHandler(IConversationRepository conversations)
    : IRequestHandler<GetChatHistoryQuery, IReadOnlyList<ConversationDto>>
{
    public async Task<IReadOnlyList<ConversationDto>> Handle(GetChatHistoryQuery request, CancellationToken cancellationToken)
    {
        var history = await conversations.GetHistoryAsync(request.PatientId, cancellationToken);

        return history
            .Select(c => new ConversationDto(
                c.Id,
                c.CreatedAt,
                c.Messages
                    .OrderBy(m => m.CreatedAt)
                    .Select(m => new MessageDto(m.Role.ToString().ToLowerInvariant(), m.Content, m.CreatedAt))
                    .ToList()))
            .ToList();
    }
}
