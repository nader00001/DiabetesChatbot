using DiabetesChatbot.Application.Common.Interfaces;
using DiabetesChatbot.Domain.Entities;
using DiabetesChatbot.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DiabetesChatbot.Infrastructure.Repositories;

public sealed class ConversationRepository(AppDbContext db) : IConversationRepository
{
    public Task<Conversation?> GetByIdAsync(Guid id, Guid patientId, CancellationToken cancellationToken = default) =>
        db.Conversations
            .Include(x => x.Messages)
            .FirstOrDefaultAsync(x => x.Id == id && x.PatientId == patientId, cancellationToken);

    public async Task<IReadOnlyList<Conversation>> GetHistoryAsync(Guid patientId, CancellationToken cancellationToken = default) =>
        await db.Conversations.AsNoTracking().Include(x => x.Messages)
            .Where(x => x.PatientId == patientId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

    public Task AddAsync(Conversation conversation, CancellationToken cancellationToken = default) => db.Conversations.AddAsync(conversation, cancellationToken).AsTask();
    public Task SaveChangesAsync(CancellationToken cancellationToken = default) => db.SaveChangesAsync(cancellationToken);
}
