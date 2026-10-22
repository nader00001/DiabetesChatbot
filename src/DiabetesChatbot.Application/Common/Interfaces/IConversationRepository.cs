using DiabetesChatbot.Domain.Entities;

namespace DiabetesChatbot.Application.Common.Interfaces;

public interface IConversationRepository
{
    Task<Conversation?> GetByIdAsync(Guid id, Guid patientId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Conversation>> GetHistoryAsync(Guid patientId, CancellationToken cancellationToken = default);
    Task AddAsync(Conversation conversation, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
