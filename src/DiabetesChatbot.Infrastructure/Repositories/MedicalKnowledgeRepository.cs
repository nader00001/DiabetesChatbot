
using DiabetesChatbot.Application.Common.Interfaces;
using DiabetesChatbot.Domain.Entities;
using DiabetesChatbot.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DiabetesChatbot.Infrastructure.Repositories;

public sealed class MedicalKnowledgeRepository(AppDbContext context)
    : IMedicalKnowledgeRepository
{
    public async Task<IReadOnlyList<MedicalKnowledge>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await context
            .Set<MedicalKnowledge>()
            .AsNoTracking()
            .OrderBy(item => item.Id)
            .ToListAsync(cancellationToken);
    }
}
