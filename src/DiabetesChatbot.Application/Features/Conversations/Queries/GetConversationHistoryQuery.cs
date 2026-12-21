using DiabetesChatbot.Application.Common.Interfaces;
using MediatR;

namespace DiabetesChatbot.Application.Features.Conversations.Queries;

public sealed record MessageDto(
    Guid Id,
    string Role,
    string Content,
    DateTime CreatedAt);

public sealed record ConversationDto(
    Guid Id,
    DateTime CreatedAt,
    IReadOnlyList<MessageDto> Messages);

public sealed record GetConversationHistoryQuery(Guid PatientId) : IRequest<IReadOnlyList<ConversationDto>>;

public sealed class GetConversationHistoryQueryHandler(IConversationRepository conversations)
    : IRequestHandler<GetConversationHistoryQuery, IReadOnlyList<ConversationDto>>
{
    public async Task<IReadOnlyList<ConversationDto>> Handle(GetConversationHistoryQuery request, CancellationToken cancellationToken)
    {
        var items = await conversations.GetHistoryAsync(request.PatientId, cancellationToken);
        return items.Select(c => new ConversationDto(
            c.Id,
            c.CreatedAt,
            c.Messages.OrderBy(m => m.CreatedAt).Select(m => new MessageDto(
                m.Id,
                m.Role.ToString().ToUpperInvariant(),
                m.Content,
                m.CreatedAt)).ToList()
        )).ToList();
    }
}
